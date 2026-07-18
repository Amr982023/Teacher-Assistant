using System;
using Domain.Common;

namespace Domain.Models
{
    public enum CashDirection
    {
        In,
        Out
    }

    public enum CashTransactionSource
    {
        Payment,
        Deduction,
        Manual
    }

    /// <summary>
    /// One line in the cash drawer ledger. Amount is always stored positive;
    /// Direction says whether it added to or subtracted from the drawer.
    /// BalanceAfter is a snapshot of the running total at the moment this
    /// transaction was recorded, so the ledger never has to recompute sums
    /// to display a running balance per row.
    /// </summary>
    public class CashTransaction : BaseEntity<int>
    {
        public DateTime DateTime { get; private set; }
        public CashDirection Direction { get; private set; }
        public CashTransactionSource Source { get; private set; }
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public string? Note { get; private set; }

        // Points back at the Payment.Id or Deduction.Id that generated this line,
        // when applicable. Null for manual entries.
        public int? ReferenceId { get; private set; }

        private CashTransaction() { }

        private CashTransaction(
            CashDirection direction, CashTransactionSource source, decimal amount,
            decimal balanceAfter, string? note, int? referenceId)
        {
            DateTime = DateTime.UtcNow;
            Direction = direction;
            Source = source;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Note = note;
            ReferenceId = referenceId;
        }

        public static Result<CashTransaction> Create(
            CashDirection direction, CashTransactionSource source, decimal amount,
            decimal balanceAfter, string? note = null, int? referenceId = null)
        {
            if (amount <= 0)
                return Result<CashTransaction>.Failure("Amount must be greater than zero.");

            return Result<CashTransaction>.Success(
                new CashTransaction(direction, source, amount, balanceAfter, note, referenceId));
        }
    }
}