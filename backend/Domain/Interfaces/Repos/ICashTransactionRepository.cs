using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface ICashTransactionRepository
    {
        Task<CashTransaction?> GetByIdAsync(int id);
        Task<IEnumerable<CashTransaction>> GetAllAsync();
        Task<IEnumerable<CashTransaction>> FindAsync(System.Linq.Expressions.Expression<Func<CashTransaction, bool>> predicate);
        Task AddAsync(CashTransaction transaction);

        /// <summary>
        /// Runs the body inside one serializable database transaction, retrying a few
        /// times when the database aborts it for a serialization conflict.
        ///
        /// Every drawer write goes through here: reading the previous balance and
        /// inserting the next line must not interleave with another cashier doing the
        /// same thing, or two lines end up with the same running balance and the drawer
        /// silently loses money.
        /// </summary>
        Task<T> ExecuteSerializedAsync<T>(Func<Task<T>> action, CancellationToken ct = default);

        /// <summary>
        /// Signed net of movements in a business-date range (inclusive), optionally
        /// restricted to one method, one session, or to physical-cash methods only.
        /// A null range means "all time".
        /// </summary>
        Task<decimal> GetNetAsync(DateOnly? from, DateOnly? to, int? methodId = null,
            int? sessionId = null, bool cashOnly = false);

        /// <summary>Same filter as <see cref="GetNetAsync"/>, but for sums split by direction.</summary>
        Task<(decimal Collected, decimal PaidOut)> GetTotalsAsync(DateOnly? from, DateOnly? to,
            int? methodId = null, int? sessionId = null);

        Task<IReadOnlyList<CashTransaction>> GetLedgerAsync(DateOnly? from, DateOnly? to,
            int? methodId, int? sessionId, int skip, int take);

        Task<int> CountAsync(DateOnly? from, DateOnly? to, int? methodId, int? sessionId);

        Task<IReadOnlyList<CashTransaction>> GetBySessionAsync(int sessionId);

        /// <summary>Rows recorded before drawer sessions existed (DrawerSessionId is null).</summary>
        Task<int> CountUnassignedAsync();

        /// <summary>Net of everything recorded strictly before a UTC instant (used to open a session).</summary>
        Task<(decimal Total, decimal Cash)> GetNetBeforeAsync(DateTime utc);

        /// <summary>Net of everything recorded before a centre-local day (used to open a date range).</summary>
        Task<(decimal Total, decimal Cash)> GetNetBeforeDateAsync(DateOnly day);

        /// <summary>
        /// Totals grouped by method, kind and direction in one query, so the summary does
        /// not pull the whole ledger into memory to add it up.
        /// </summary>
        Task<IReadOnlyList<CashTotalsRow>> GetGroupedTotalsAsync(DateOnly? from, DateOnly? to, int? sessionId = null);
    }
}

namespace Domain.Interfaces.Repos
{
    /// <summary>One grouped bucket of the drawer ledger.</summary>
    public sealed record CashTotalsRow(
        int? MethodId, string MethodName, bool IsCash,
        Domain.Models.CashTransactionKind Kind, Domain.Models.CashDirection Direction,
        decimal Amount, int Count);
}
