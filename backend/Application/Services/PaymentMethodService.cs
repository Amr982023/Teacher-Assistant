using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IUnitOfWork _uow;

        public PaymentMethodService(IUnitOfWork uow) => _uow = uow;

        public async Task<Result<IReadOnlyList<PaymentMethodDto>>> GetAllAsync(bool onlyActive = false)
        {
            var items = await _uow.PaymentMethods.GetOrderedAsync(onlyActive);
            IReadOnlyList<PaymentMethodDto> dtos = items.Select(ToDto).ToList();
            return Result<IReadOnlyList<PaymentMethodDto>>.Success(dtos);
        }

        public async Task<Result<PaymentMethodDto>> CreateAsync(CreatePaymentMethodRequest request)
        {
            if (await _uow.PaymentMethods.IsNameTakenAsync(request.Name))
                return Result<PaymentMethodDto>.Failure("توجد طريقة دفع بنفس الاسم.");

            var created = PaymentMethod.Create(request.Name, request.IsCash, request.SortOrder);
            if (!created.IsSuccess)
                return Result<PaymentMethodDto>.Failure(created.ErrorMessage!);

            await _uow.PaymentMethods.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();
            return Result<PaymentMethodDto>.Success(ToDto(created.Value!));
        }

        public async Task<Result<PaymentMethodDto>> UpdateAsync(int id, UpdatePaymentMethodRequest request)
        {
            var method = await _uow.PaymentMethods.GetByIdAsync(id);
            if (method is null)
                return Result<PaymentMethodDto>.Failure("طريقة الدفع غير موجودة.");

            if (await _uow.PaymentMethods.IsNameTakenAsync(request.Name, id))
                return Result<PaymentMethodDto>.Failure("توجد طريقة دفع بنفس الاسم.");

            var updated = method.Update(request.Name, request.IsCash, request.SortOrder);
            if (!updated.IsSuccess)
                return Result<PaymentMethodDto>.Failure(updated.ErrorMessage!);

            method.SetActive(request.IsActive);

            await _uow.PaymentMethods.UpdateAsync(method);
            await _uow.SaveChangesAsync();
            return Result<PaymentMethodDto>.Success(ToDto(method));
        }

        private static PaymentMethodDto ToDto(PaymentMethod m) =>
            new(m.Id, m.Name, m.IsCash, m.IsActive, m.SortOrder);
    }
}
