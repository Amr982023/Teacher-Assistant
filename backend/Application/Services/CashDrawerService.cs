using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class CashDrawerService : ICashDrawerService
    {
        private readonly IUnitOfWork _uow;
        private readonly IBusinessClock _clock;

        public CashDrawerService(IUnitOfWork uow, IBusinessClock clock)
        {
            _uow = uow;
            _clock = clock;
        }

        private static CashMovementLine ToLine(CashTransaction t) => new(
            t.PaymentMethodId,
            t.PaymentMethod?.Name ?? "غير محددة",
            t.PaymentMethod?.IsCash ?? false,
            t.Direction,
            t.Amount);

        private static CashMethodLineDto ToMethodDto(CashMethodSplit s) => new(
            s.MethodId, s.MethodName, s.IsCash, s.Collected, s.Refunded, s.Net, s.Count);

        private static CashTransactionDto ToDto(CashTransaction t) => new(
            t.Id,
            t.DateTime,
            t.BusinessDate,
            t.Direction.ToString(),
            t.Source.ToString(),
            t.Kind.ToString(),
            t.Amount,
            t.BalanceAfter,
            t.Note,
            t.ReferenceId,
            t.PaymentMethodId,
            t.PaymentMethod?.Name ?? "غير محددة",
            t.PaymentMethod?.IsCash ?? false,
            t.DrawerSessionId,
            t.RecordedByUserId);

        private async Task<DrawerSessionDto> BuildSessionDtoAsync(DrawerSession session)
        {
            var movements = await _uow.CashTransactions.GetBySessionAsync(session.Id);
            var lines = movements.Select(ToLine).ToList();

            var collected = movements.Where(t => t.Direction == CashDirection.In).Sum(t => t.Amount);
            var paidOut = movements.Where(t => t.Direction == CashDirection.Out).Sum(t => t.Amount);

            var expected = session.ExpectedClosing
                ?? CashDrawerMath.ExpectedClosing(session.OpeningBalance, lines);
            var expectedCash = session.ExpectedCashClosing
                ?? CashDrawerMath.ExpectedCashClosing(session.OpeningCash, lines);

            return new DrawerSessionDto(
                session.Id,
                session.OpenedAt,
                session.OpenedBy?.FullName ?? "-",
                session.OpeningBalance,
                session.OpeningCash,
                session.Status.ToString(),
                session.IsAutoOpened,
                session.ClosedAt,
                session.ClosedBy?.FullName,
                expected,
                expectedCash,
                session.CountedCash,
                session.Variance,
                session.Notes,
                session.CloseNotes,
                movements.Count,
                CashDrawerMath.Round(collected),
                CashDrawerMath.Round(paidOut),
                CashDrawerMath.SplitByMethod(lines).Select(ToMethodDto).ToList());
        }

        // --------------------------------------------------------------- sessions

        public async Task<Result<DrawerSessionDto>> GetCurrentSessionAsync()
        {
            var session = await _uow.DrawerSessions.GetOpenAsync();
            if (session is null)
                return Result<DrawerSessionDto>.Failure("لا يوجد صندوق مفتوح حالياً.");

            return Result<DrawerSessionDto>.Success(await BuildSessionDtoAsync(session));
        }

        public async Task<Result<DrawerSessionDto>> OpenSessionAsync(int userId, string? notes)
        {
            if (userId <= 0)
                return Result<DrawerSessionDto>.Failure("تعذر تحديد المستخدم الذي يفتح الصندوق.");

            return await _uow.CashTransactions.ExecuteSerializedAsync(async () =>
            {
                var existing = await _uow.DrawerSessions.GetOpenAsync();
                if (existing is not null)
                    return Result<DrawerSessionDto>.Failure("يوجد صندوق مفتوح بالفعل. أغلقه أولاً قبل فتح صندوق جديد.");

                var before = await _uow.CashTransactions.GetNetBeforeAsync(_clock.UtcNow);

                var opened = DrawerSession.Open(
                    userId,
                    CashDrawerMath.Round(before.Total),
                    CashDrawerMath.Round(before.Cash),
                    false,
                    notes);

                if (!opened.IsSuccess)
                    return Result<DrawerSessionDto>.Failure(opened.ErrorMessage!);

                await _uow.DrawerSessions.AddAsync(opened.Value!);
                await _uow.SaveChangesAsync();

                return Result<DrawerSessionDto>.Success(await BuildSessionDtoAsync(opened.Value!));
            });
        }

        public async Task<Result<DrawerSessionDto>> CloseSessionAsync(int userId, int sessionId, decimal countedCash, string? notes)
        {
            if (userId <= 0)
                return Result<DrawerSessionDto>.Failure("تعذر تحديد المستخدم الذي يغلق الصندوق.");

            return await _uow.CashTransactions.ExecuteSerializedAsync(async () =>
            {
                var session = await _uow.DrawerSessions.GetWithUsersAsync(sessionId);
                if (session is null)
                    return Result<DrawerSessionDto>.Failure("جلسة الصندوق غير موجودة.");

                if (session.Status == DrawerSessionStatus.Closed)
                    return Result<DrawerSessionDto>.Failure("جلسة الصندوق مغلقة بالفعل.");

                var movements = await _uow.CashTransactions.GetBySessionAsync(sessionId);
                var lines = movements.Select(ToLine).ToList();

                var expected = CashDrawerMath.ExpectedClosing(session.OpeningBalance, lines);
                var expectedCash = CashDrawerMath.ExpectedCashClosing(session.OpeningCash, lines);

                var closed = session.Close(userId, expected, expectedCash,
                    CashDrawerMath.Round(countedCash), notes);

                if (!closed.IsSuccess)
                    return Result<DrawerSessionDto>.Failure(closed.ErrorMessage!);

                await _uow.DrawerSessions.UpdateAsync(session);
                await _uow.SaveChangesAsync();

                return Result<DrawerSessionDto>.Success(await BuildSessionDtoAsync(session));
            });
        }

        public async Task<Result<DrawerSessionDto>> GetSessionAsync(int sessionId)
        {
            var session = await _uow.DrawerSessions.GetWithUsersAsync(sessionId);
            if (session is null)
                return Result<DrawerSessionDto>.Failure("جلسة الصندوق غير موجودة.");

            return Result<DrawerSessionDto>.Success(await BuildSessionDtoAsync(session));
        }

        public async Task<Result<PagedResult<DrawerSessionDto>>> GetSessionsAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            var (items, total) = await _uow.DrawerSessions.GetPagedAsync(page, pageSize);

            var dtos = new List<DrawerSessionDto>();
            foreach (var session in items)
                dtos.Add(await BuildSessionDtoAsync(session));

            return Result<PagedResult<DrawerSessionDto>>.Success(
                new PagedResult<DrawerSessionDto>(dtos, total, page, pageSize));
        }

        // ------------------------------------------------------------- reporting

        public async Task<Result<CashDrawerSummaryDto>> GetSummaryAsync(DateOnly? from, DateOnly? to)
        {
            if (from.HasValue && to.HasValue && from.Value > to.Value)
                return Result<CashDrawerSummaryDto>.Failure("بداية الفترة بعد نهايتها.");

            decimal openingTotal = 0m, openingCash = 0m;
            if (from.HasValue)
            {
                var before = await _uow.CashTransactions.GetNetBeforeDateAsync(from.Value);
                openingTotal = CashDrawerMath.Round(before.Total);
                openingCash = CashDrawerMath.Round(before.Cash);
            }

            var rows = await _uow.CashTransactions.GetGroupedTotalsAsync(from, to);

            var collected = rows.Where(r => r.Direction == CashDirection.In).Sum(r => r.Amount);
            var paidOut = rows.Where(r => r.Direction == CashDirection.Out).Sum(r => r.Amount);
            var refunded = rows.Where(r => r.Direction == CashDirection.Out && r.Kind == CashTransactionKind.Refund).Sum(r => r.Amount);
            var expenses = rows.Where(r => r.Direction == CashDirection.Out && r.Kind == CashTransactionKind.Expense).Sum(r => r.Amount);
            var manualIn = rows.Where(r => r.Direction == CashDirection.In && r.Kind == CashTransactionKind.Manual).Sum(r => r.Amount);
            var manualOut = rows.Where(r => r.Direction == CashDirection.Out && r.Kind == CashTransactionKind.Manual).Sum(r => r.Amount);
            var cashNet = rows.Where(r => r.IsCash).Sum(r => r.Direction == CashDirection.In ? r.Amount : -r.Amount);

            var byMethod = rows
                .GroupBy(r => new { r.MethodId, r.MethodName, r.IsCash })
                .Select(g => new CashMethodLineDto(
                    g.Key.MethodId,
                    g.Key.MethodName,
                    g.Key.IsCash,
                    CashDrawerMath.Round(g.Where(r => r.Direction == CashDirection.In).Sum(r => r.Amount)),
                    CashDrawerMath.Round(g.Where(r => r.Direction == CashDirection.Out).Sum(r => r.Amount)),
                    CashDrawerMath.Round(g.Sum(r => r.Direction == CashDirection.In ? r.Amount : -r.Amount)),
                    g.Sum(r => r.Count)))
                .OrderByDescending(x => x.Net)
                .ToList();

            var netMovement = CashDrawerMath.Round(collected - paidOut);
            var expectedClosing = CashDrawerMath.Round(openingTotal + netMovement);
            var expectedCash = CashDrawerMath.Round(openingCash + cashNet);

            var allTimeNet = CashDrawerMath.Round(await _uow.CashTransactions.GetNetAsync(null, null));

            return Result<CashDrawerSummaryDto>.Success(new CashDrawerSummaryDto(
                from,
                to,
                openingTotal,
                openingCash,
                CashDrawerMath.Round(collected),
                CashDrawerMath.Round(refunded),
                CashDrawerMath.Round(manualIn),
                CashDrawerMath.Round(manualOut),
                CashDrawerMath.Round(expenses),
                netMovement,
                expectedClosing,
                expectedCash,
                allTimeNet,
                rows.Sum(r => r.Count),
                await _uow.CashTransactions.CountUnassignedAsync(),
                byMethod));
        }

        public async Task<Result<PagedResult<CashTransactionDto>>> GetLedgerAsync(
            DateOnly? from, DateOnly? to, int? methodId, int? sessionId, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 200) pageSize = 200;

            var total = await _uow.CashTransactions.CountAsync(from, to, methodId, sessionId);
            var items = await _uow.CashTransactions.GetLedgerAsync(
                from, to, methodId, sessionId, (page - 1) * pageSize, pageSize);

            return Result<PagedResult<CashTransactionDto>>.Success(
                new PagedResult<CashTransactionDto>(items.Select(ToDto), total, page, pageSize));
        }

        // ---------------------------------------------------------------- writes

        private async Task<Result<CashTransaction>> AppendMovementCoreAsync(
            CashDirection direction,
            CashTransactionSource source,
            CashTransactionKind kind,
            decimal amount,
            int? paymentMethodId,
            string? note,
            int? referenceId,
            int? userId,
            bool autoOpenSession)
        {
            if (amount <= 0)
                return Result<CashTransaction>.Failure("المبلغ يجب أن يكون أكبر من صفر.");

            amount = CashDrawerMath.Round(amount);

            PaymentMethod? method = null;
            if (paymentMethodId.HasValue)
            {
                method = await _uow.PaymentMethods.GetByIdAsync(paymentMethodId.Value);
                if (method is null)
                    return Result<CashTransaction>.Failure("طريقة الدفع غير موجودة.");
                if (!method.IsActive)
                    return Result<CashTransaction>.Failure("طريقة الدفع موقوفة ولا يمكن استخدامها.");
            }
            else
            {
                method = await _uow.PaymentMethods.GetCashMethodAsync();
                paymentMethodId = method?.Id;
            }

            var occurredAt = _clock.UtcNow;
            var businessDate = _clock.ToBusinessDate(occurredAt);

            return await _uow.CashTransactions.ExecuteSerializedAsync(async () =>
            {
                var session = await _uow.DrawerSessions.GetOpenAsync();

                if (session is null)
                {
                    if (!autoOpenSession || !userId.HasValue || userId.Value <= 0)
                        return Result<CashTransaction>.Failure(
                            "لا يوجد صندوق مفتوح. افتح جلسة صندوق قبل تسجيل أي حركة نقدية.");

                    var before = await _uow.CashTransactions.GetNetBeforeAsync(occurredAt);
                    var opened = DrawerSession.Open(
                        userId.Value,
                        CashDrawerMath.Round(before.Total),
                        CashDrawerMath.Round(before.Cash),
                        true,
                        "فتح تلقائي مع أول حركة في الصندوق.");

                    if (!opened.IsSuccess)
                        return Result<CashTransaction>.Failure(opened.ErrorMessage!);

                    await _uow.DrawerSessions.AddAsync(opened.Value!);
                    await _uow.SaveChangesAsync();
                    session = opened.Value!;
                }

                var sessionNet = await _uow.CashTransactions.GetNetAsync(null, null, null, session.Id);
                var balance = CashDrawerMath.Round(session.OpeningBalance + sessionNet);
                var balanceAfter = CashDrawerMath.Round(
                    direction == CashDirection.In ? balance + amount : balance - amount);

                var created = CashTransaction.Create(
                    direction, source, kind, amount, balanceAfter, note, referenceId,
                    paymentMethodId, session.Id, userId, occurredAt, businessDate);

                if (!created.IsSuccess)
                    return Result<CashTransaction>.Failure(created.ErrorMessage!);

                await _uow.CashTransactions.AddAsync(created.Value!);
                await _uow.SaveChangesAsync();

                return Result<CashTransaction>.Success(created.Value!);
            });
        }

        private Task<Result<CashTransaction>> AppendMovementAsync(
            CashDirection direction, CashTransactionSource source, CashTransactionKind kind, decimal amount,
            int? paymentMethodId, string? note, int? referenceId, int? userId, bool autoOpenSession)
            => _uow.CashTransactions.ExecuteSerializedAsync(() => AppendMovementCoreAsync(
                direction, source, kind, amount, paymentMethodId, note, referenceId, userId, autoOpenSession));

        public Task<Result<CashTransaction>> RecordPaymentInOpenTransactionAsync(
            int paymentId, decimal amount, int? paymentMethodId, int? userId, string? note = null,
            CashTransactionKind kind = CashTransactionKind.Collection)
            => AppendMovementCoreAsync(
                CashDirection.In, CashTransactionSource.Payment, kind, amount, paymentMethodId,
                note ?? ("دفعة #" + paymentId), paymentId, userId, true);

        public Task<Result<CashTransaction>> RecordPaymentAsync(
            int paymentId, decimal amount, int? paymentMethodId, int? userId,
            string? note = null, CashTransactionKind kind = CashTransactionKind.Collection)
            => AppendMovementAsync(
                CashDirection.In, CashTransactionSource.Payment, kind, amount, paymentMethodId,
                note ?? ("دفعة #" + paymentId), paymentId, userId, true);

        public Task<Result<CashTransaction>> RecordDeductionAsync(
            int deductionId, decimal amount, int? paymentMethodId, int? userId, string? note = null)
            => AppendMovementAsync(
                CashDirection.Out, CashTransactionSource.Deduction, CashTransactionKind.Expense, amount,
                paymentMethodId, note ?? ("خصم #" + deductionId), deductionId, userId, true);

        public Task<Result<CashTransaction>> RecordReversalAsync(
            CashTransactionSource source, int referenceId, decimal amount, int? userId, string note)
        {
            var direction = source == CashTransactionSource.Deduction ? CashDirection.In : CashDirection.Out;
            return AppendMovementAsync(
                direction, source, CashTransactionKind.Reversal, amount, null, note, referenceId, userId, true);
        }

        public Task<Result<CashTransaction>> AddManualAsync(
            CashDirection direction, decimal amount, string note, int? paymentMethodId, int userId)
        {
            if (string.IsNullOrWhiteSpace(note))
                return Task.FromResult(Result<CashTransaction>.Failure("البيان مطلوب لأي حركة يدوية."));

            return AppendMovementAsync(
                direction, CashTransactionSource.Manual, CashTransactionKind.Manual, amount,
                paymentMethodId, note.Trim(), null, userId, true);
        }
    }
}
