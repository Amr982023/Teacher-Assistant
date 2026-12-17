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
    /// What kind of movement this line is. Direction alone cannot tell a collection
    /// from a refund or a correction, and the closing needs that distinction to
    /// report "collected" honestly.
    /// </summary>
    public enum CashTransactionKind
    {
        /// <summary>Money received with a payment row (the first collection).</summary>
        Collection,

        /// <summary>Money received later against an existing payment (settle balance).</summary>
        Settlement,

        /// <summary>Money paid back to a student.</summary>
        Refund,

        /// <summary>An expense paid out of the box.</summary>
        Expense,

        /// <summary>A compensating line written when a payment or deduction is deleted.</summary>
        Reversal,

        /// <summary>Anything entered by hand that is not tied to a payment or expense.</summary>
        Manual
    }

    /// <summary>
    /// One line in the cash drawer ledger: a single movement of money.
    ///
    /// Amount is always stored positive; Direction says whether it added to or
    /// subtracted from the drawer. BusinessDate is the day this movement belongs to
    /// in the centre's own timezone, fixed at write time so a day never changes
    /// meaning later (a closing cannot move under you when the timezone setting or
    /// daylight saving changes).
    ///
    /// BalanceAfter is the drawer's running total at the moment of writing, inside
    /// the session this line belongs to. It is written under a serializable
    /// transaction so two cashiers cannot both read the same previous balance.
    /// </summary>
    public class CashTransaction : BaseEntity<int>
    {
        public DateTime DateTime { get; private set; }

        /// <summary>The centre-local calendar day (Africa/Cairo by default) this movement belongs to.</summary>
        public DateOnly BusinessDate { get; private set; }

        public CashDirection Direction { get; private set; }
        public CashTransactionSource Source { get; private set; }
        public CashTransactionKind Kind { get; private set; }
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public string? Note { get; private set; }

        // Points back at the Payment.Id or Deduction.Id that generated this line,
        // when applicable. Null for manual entries.
        public int? ReferenceId { get; private set; }

        /// <summary>
        /// How the money moved. Nullable so rows recorded before this column existed
        /// keep working; the drawer reports them as "غير محددة" rather than dropping them.
        /// </summary>
        public int? PaymentMethodId { get; private set; }
        public PaymentMethod? PaymentMethod { get; private set; }

        /// <summary>The session this movement belongs to. Null only for rows recorded before sessions existed.</summary>
        public int? DrawerSessionId { get; private set; }
        public DrawerSession? DrawerSession { get; private set; }

        /// <summary>Who recorded it. Null on rows from before this column existed.</summary>
        public int? RecordedByUserId { get; private set; }

        private CashTransaction() { }

        private CashTransaction(
            DateTime dateTime, DateOnly businessDate, CashDirection direction, CashTransactionSource source,
            CashTransactionKind kind, decimal amount, decimal balanceAfter, string? note, int? referenceId,
            int? paymentMethodId, int? drawerSessionId, int? recordedByUserId)
        {
            DateTime = dateTime;
            BusinessDate = businessDate;
            Direction = direction;
            Source = source;
            Kind = kind;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Note = note;
            ReferenceId = referenceId;
            PaymentMethodId = paymentMethodId;
            DrawerSessionId = drawerSessionId;
            RecordedByUserId = recordedByUserId;
        }

        public static Result<CashTransaction> Create(
            CashDirection direction, CashTransactionSource source, CashTransactionKind kind, decimal amount,
            decimal balanceAfter, string? note = null, int? referenceId = null, int? paymentMethodId = null,
            int? drawerSessionId = null, int? recordedByUserId = null, DateTime? occurredAtUtc = null,
            DateOnly? businessDate = null)
        {
            if (amount <= 0)
                return Result<CashTransaction>.Failure("المبلغ يجب أن يكون أكبر من صفر.");

            var utc = occurredAtUtc ?? DateTime.UtcNow;

            return Result<CashTransaction>.Success(new CashTransaction(
                utc, businessDate ?? DateOnly.FromDateTime(utc), direction, source, kind, amount, balanceAfter,
                note, referenceId, paymentMethodId, drawerSessionId, recordedByUserId));
        }
    }
}
