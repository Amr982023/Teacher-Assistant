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
    // NOTE: this reads the full CashTransactions table into memory to filter/paginate,
    // matching the pattern already used elsewhere in this codebase (e.g. Payments.outstanding).
    // Fine for a single-center admin tool; if the ledger grows very large, push the
    // filtering into the repository via an IQueryable-based FindAsync instead.
    public class CashDrawerService : ICashDrawerService
    {
        private readonly IUnitOfWork _uow;
        public CashDrawerService(IUnitOfWork uow) => _uow = uow;

        private async Task<decimal> GetCurrentBalanceAsync()
        {
            var all = await _uow.CashTransactions.GetAllAsync();
            var last = all.OrderByDescending(t => t.Id).FirstOrDefault();
            return last?.BalanceAfter ?? 0m;
        }

        // Every ledger-writing method funnels through here so BalanceAfter is always
        // computed from the true latest balance at write time.
        private async Task<Result<CashTransaction>> RecordAsync(
            CashDirection direction, CashTransactionSource source, decimal amount, string? note, int? referenceId)
        {
            var currentBalance = await GetCurrentBalanceAsync();
            var newBalance = direction == CashDirection.In ? currentBalance + amount : currentBalance - amount;

            var created = CashTransaction.Create(direction, source, amount, newBalance, note, referenceId);
            if (!created.IsSuccess)
                return created;

            await _uow.CashTransactions.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();
            return created;
        }

        public Task<Result<CashTransaction>> RecordPaymentAsync(int paymentId, decimal amount, string? note = null)
            => RecordAsync(CashDirection.In, CashTransactionSource.Payment, amount, note ?? $"Payment #{paymentId}", paymentId);

        public Task<Result<CashTransaction>> RecordDeductionAsync(int deductionId, decimal amount, string? note = null)
            => RecordAsync(CashDirection.Out, CashTransactionSource.Deduction, amount, note ?? $"Deduction #{deductionId}", deductionId);

        public Task<Result<CashTransaction>> RecordReversalAsync(CashTransactionSource source, int referenceId, decimal amount, string note)
        {
            // Reversing a Deduction (an "Out") puts money back "In", and vice versa.
            var reversalDirection = source == CashTransactionSource.Deduction ? CashDirection.In : CashDirection.Out;
            return RecordAsync(reversalDirection, source, amount, note, referenceId);
        }

        public Task<Result<CashTransaction>> AddManualAsync(CashDirection direction, decimal amount, string note)
            => RecordAsync(direction, CashTransactionSource.Manual, amount, note, null);

        public async Task<Result<CashDrawerSummaryDto>> GetSummaryAsync(DateTime? from, DateTime? to)
        {
            var all = await _uow.CashTransactions.GetAllAsync();
            var filtered = all.Where(t =>
                (!from.HasValue || t.DateTime >= from.Value) &&
                (!to.HasValue || t.DateTime < to.Value.AddDays(1)))
                .ToList();

            var totalIn = filtered.Where(t => t.Direction == CashDirection.In).Sum(t => t.Amount);
            var totalOut = filtered.Where(t => t.Direction == CashDirection.Out).Sum(t => t.Amount);
            var currentBalance = await GetCurrentBalanceAsync();

            return Result<CashDrawerSummaryDto>.Success(new CashDrawerSummaryDto(
                currentBalance, totalIn, totalOut, totalIn - totalOut, filtered.Count));
        }

        public async Task<Result<PagedResult<CashTransactionDto>>> GetLedgerAsync(DateTime? from, DateTime? to, int page, int pageSize)
        {
            var all = await _uow.CashTransactions.GetAllAsync();
            var filtered = all.Where(t =>
                (!from.HasValue || t.DateTime >= from.Value) &&
                (!to.HasValue || t.DateTime < to.Value.AddDays(1)))
                .OrderByDescending(t => t.Id)
                .ToList();

            var total = filtered.Count;
            var pageItems = filtered.Skip((page - 1) * pageSize).Take(pageSize).Select(ToDto);

            return Result<PagedResult<CashTransactionDto>>.Success(
                new PagedResult<CashTransactionDto>(pageItems, total, page, pageSize));
        }

        private static CashTransactionDto ToDto(CashTransaction t) => new(
            t.Id, t.DateTime, t.Direction.ToString(), t.Source.ToString(),
            t.Amount, t.BalanceAfter, t.Note, t.ReferenceId);
    }
}