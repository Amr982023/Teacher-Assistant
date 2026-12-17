using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class CashTransactionRepository : ICashTransactionRepository
    {
        private readonly CenterDbContext _context;

        public CashTransactionRepository(CenterDbContext context) => _context = context;

        private IQueryable<CashTransaction> Query => _context.CashTransactions;

        public async Task<CashTransaction?> GetByIdAsync(int id) =>
            await Query.Include(t => t.PaymentMethod).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<CashTransaction>> GetAllAsync() =>
            await Query.Include(t => t.PaymentMethod).ToListAsync();

        public async Task<IEnumerable<CashTransaction>> FindAsync(Expression<Func<CashTransaction, bool>> predicate) =>
            await Query.Where(predicate).Include(t => t.PaymentMethod).ToListAsync();

        public async Task AddAsync(CashTransaction transaction) =>
            await _context.CashTransactions.AddAsync(transaction);

        public async Task<T> ExecuteSerializedAsync<T>(Func<Task<T>> action, CancellationToken ct = default)
        {
            const int maxAttempts = 4;

            for (var attempt = 1; ; attempt++)
            {
                await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                try
                {
                    var result = await action();
                    await tx.CommitAsync(ct);
                    return result;
                }
                catch (Exception ex) when (attempt < maxAttempts && IsSerializationConflict(ex))
                {
                    await tx.RollbackAsync(ct);
                    _context.ChangeTracker.Clear();
                    await Task.Delay(20 * attempt, ct);
                }
            }
        }

        private static bool IsSerializationConflict(Exception ex)
        {
            for (var current = ex; current is not null; current = current.InnerException)
            {
                var message = current.Message ?? string.Empty;
                if (message.Contains("40001", StringComparison.Ordinal) ||
                    message.Contains("40P01", StringComparison.Ordinal) ||
                    message.Contains("could not serialize", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("deadlock", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private IQueryable<CashTransaction> Filtered(DateOnly? from, DateOnly? to, int? methodId, int? sessionId)
        {
            var query = Query.AsQueryable();

            if (from.HasValue) query = query.Where(t => t.BusinessDate >= from.Value);
            if (to.HasValue) query = query.Where(t => t.BusinessDate <= to.Value);
            if (methodId.HasValue) query = query.Where(t => t.PaymentMethodId == methodId.Value);
            if (sessionId.HasValue) query = query.Where(t => t.DrawerSessionId == sessionId.Value);

            return query;
        }

        public async Task<decimal> GetNetAsync(DateOnly? from, DateOnly? to, int? methodId = null,
            int? sessionId = null, bool cashOnly = false)
        {
            var query = Filtered(from, to, methodId, sessionId);
            if (cashOnly) query = query.Where(t => t.PaymentMethod != null && t.PaymentMethod.IsCash);

            return await query.SumAsync(t => t.Direction == CashDirection.In ? t.Amount : -t.Amount);
        }

        public async Task<(decimal Collected, decimal PaidOut)> GetTotalsAsync(DateOnly? from, DateOnly? to,
            int? methodId = null, int? sessionId = null)
        {
            var query = Filtered(from, to, methodId, sessionId);

            var collected = await query.Where(t => t.Direction == CashDirection.In).SumAsync(t => t.Amount);
            var paidOut = await query.Where(t => t.Direction == CashDirection.Out).SumAsync(t => t.Amount);
            return (collected, paidOut);
        }

        public async Task<IReadOnlyList<CashTransaction>> GetLedgerAsync(DateOnly? from, DateOnly? to,
            int? methodId, int? sessionId, int skip, int take)
        {
            if (skip < 0) skip = 0;
            if (take <= 0) take = 20;

            return await Filtered(from, to, methodId, sessionId)
                .Include(t => t.PaymentMethod)
                .OrderByDescending(t => t.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public Task<int> CountAsync(DateOnly? from, DateOnly? to, int? methodId, int? sessionId)
            => Filtered(from, to, methodId, sessionId).CountAsync();

        public async Task<IReadOnlyList<CashTransaction>> GetBySessionAsync(int sessionId)
            => await Query.Where(t => t.DrawerSessionId == sessionId)
                          .Include(t => t.PaymentMethod)
                          .OrderBy(t => t.Id)
                          .ToListAsync();

        public Task<int> CountUnassignedAsync()
            => Query.CountAsync(t => t.DrawerSessionId == null);

        public async Task<(decimal Total, decimal Cash)> GetNetBeforeAsync(DateTime utc)
        {
            var total = await Query.Where(t => t.DateTime < utc)
                .SumAsync(t => t.Direction == CashDirection.In ? t.Amount : -t.Amount);

            var cash = await Query.Where(t => t.DateTime < utc && t.PaymentMethod != null && t.PaymentMethod.IsCash)
                .SumAsync(t => t.Direction == CashDirection.In ? t.Amount : -t.Amount);

            return (total, cash);
        }

        public async Task<(decimal Total, decimal Cash)> GetNetBeforeDateAsync(DateOnly day)
        {
            var total = await Query.Where(t => t.BusinessDate < day)
                .SumAsync(t => t.Direction == CashDirection.In ? t.Amount : -t.Amount);

            var cash = await Query.Where(t => t.BusinessDate < day && t.PaymentMethod != null && t.PaymentMethod.IsCash)
                .SumAsync(t => t.Direction == CashDirection.In ? t.Amount : -t.Amount);

            return (total, cash);
        }

        public async Task<IReadOnlyList<CashTotalsRow>> GetGroupedTotalsAsync(DateOnly? from, DateOnly? to, int? sessionId = null)
        {
            var query = Filtered(from, to, null, sessionId);

            var rows = await query
                .GroupBy(t => new
                {
                    t.PaymentMethodId,
                    MethodName = t.PaymentMethod != null ? t.PaymentMethod.Name : null,
                    IsCash = t.PaymentMethod != null && t.PaymentMethod.IsCash,
                    t.Kind,
                    t.Direction
                })
                .Select(g => new
                {
                    g.Key.PaymentMethodId,
                    g.Key.MethodName,
                    g.Key.IsCash,
                    g.Key.Kind,
                    g.Key.Direction,
                    Amount = g.Sum(t => t.Amount),
                    Count = g.Count()
                })
                .ToListAsync();

            return rows.Select(r => new CashTotalsRow(
                r.PaymentMethodId,
                r.MethodName ?? "غير محددة",
                r.IsCash,
                r.Kind,
                r.Direction,
                r.Amount,
                r.Count)).ToList();
        }
    }
}
