using Domain.Common;
namespace Domain.Models
{
    /// <summary>
    /// Single-row settings table (lookup) holding the grace period, in days, after a month
    /// ends before an unpaid outstanding record is flagged as "late" for alerting.
    /// </summary>
    public class PaymentSettings : BaseEntity<int>
    {
        public int DueDays { get; private set; } = 7;

        private PaymentSettings() { }
        private PaymentSettings(int dueDays)
        {
            DueDays = dueDays;
        }

        public static Result<PaymentSettings> Create(int dueDays)
        {
            if (dueDays < 0)
                return Result<PaymentSettings>.Failure("Due days cannot be negative.");
            return Result<PaymentSettings>.Success(new PaymentSettings(dueDays));
        }

        public void Update(int dueDays)
        {
            if (dueDays >= 0)
                DueDays = dueDays;
        }
    }
}