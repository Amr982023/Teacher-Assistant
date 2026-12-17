using System;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class DeductionService : IDeductionService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICashDrawerService _cashDrawer;

        public DeductionService(IUnitOfWork uow, ICashDrawerService cashDrawer)
        {
            _uow = uow;
            _cashDrawer = cashDrawer;
        }

        public async Task<Result<Deduction>> CreateAsync(
            string name, string? description, decimal amount, int? studentId, int? groupId,
            int? paymentMethodId = null, int? performedByUserId = null)
        {
            Student? student = null;
            if (studentId.HasValue)
            {
                student = await _uow.Students.GetByIdAsync(studentId.Value);
                if (student is null)
                    return Result<Deduction>.Failure("Student not found.");
            }

            Group? group = null;
            if (groupId.HasValue)
            {
                group = await _uow.Groups.GetByIdAsync(groupId.Value);
                if (group is null)
                    return Result<Deduction>.Failure("Group not found.");
            }

            var created = Deduction.Create(name, description, amount, student, group);
            if (!created.IsSuccess)
                return created;

            await _uow.Deductions.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();

            // Every deduction pulls money out of the drawer.
            var drawer = await _cashDrawer.RecordDeductionAsync(
                created.Value!.Id, amount, paymentMethodId, performedByUserId, $"خصم: {name}");

            if (!drawer.IsSuccess)
                return Result<Deduction>.Failure(
                    $"حُفظ الخصم #{created.Value.Id} لكن لم يُقيَّد في الصندوق: {drawer.ErrorMessage}");

            return created;
        }

        public async Task<Result<PagedResult<DeductionDto>>> GetPagedAsync(DateTime? from, DateTime? to, int page, int pageSize)
        {
            var all = await _uow.Deductions.GetAllAsync();
            var filtered = all.Where(d =>
                (!from.HasValue || d.DateTime >= from.Value) &&
                (!to.HasValue || d.DateTime < to.Value.AddDays(1)))
                .OrderByDescending(d => d.DateTime)
                .ToList();

            var total = filtered.Count;
            var pageItems = filtered.Skip((page - 1) * pageSize).Take(pageSize).Select(ToDto);

            return Result<PagedResult<DeductionDto>>.Success(
                new PagedResult<DeductionDto>(pageItems, total, page, pageSize));
        }

        public async Task<Result<bool>> DeleteAsync(int id, int? performedByUserId = null)
        {
            var deduction = await _uow.Deductions.GetByIdAsync(id);
            if (deduction is null)
                return Result<bool>.Failure("Deduction not found.");

            await _uow.Deductions.DeleteAsync(deduction);
            await _uow.SaveChangesAsync();

            // Put the money back in the ledger rather than mutating history.
            await _cashDrawer.RecordReversalAsync(
                CashTransactionSource.Deduction, id, deduction.Amount, performedByUserId,
                $"عكس حذف الخصم «{deduction.Name}»");

            return Result<bool>.Success(true);
        }

        private static DeductionDto ToDto(Deduction d) => new(
            d.Id, d.Name, d.Description, d.Amount, d.DateTime,
            d.Student?.Id, d.Student?.FullName, d.Group?.Id, d.Group?.Name);
    }
}