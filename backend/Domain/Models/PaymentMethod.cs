using System;
using Domain.Common;

namespace Domain.Models
{
    /// <summary>
    /// How money actually arrived: cash, bank transfer, wallet, card.
    ///
    /// This is a lookup, not a free-text field, because the cash drawer reconciles
    /// per method: the cash line is what a person counts in the box, while the other
    /// lines must still appear so the total matches the bank.
    ///
    /// <see cref="IsCash"/> marks the methods that physically sit in the drawer.
    /// Only those are counted when closing a session.
    /// </summary>
    public class PaymentMethod : BaseEntity<int>
    {
        public string Name { get; private set; } = default!;

        /// <summary>True for physical cash — the methods included in a drawer count.</summary>
        public bool IsCash { get; private set; }

        public bool IsActive { get; private set; } = true;

        /// <summary>Display order in dropdowns; ties fall back to Name.</summary>
        public int SortOrder { get; private set; }

        private PaymentMethod() { }

        private PaymentMethod(string name, bool isCash, int sortOrder)
        {
            Name = name.Trim();
            IsCash = isCash;
            SortOrder = sortOrder;
            IsActive = true;
        }

        public static Result<PaymentMethod> Create(string name, bool isCash, int sortOrder = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<PaymentMethod>.Failure("اسم طريقة الدفع مطلوب.");

            return Result<PaymentMethod>.Success(new PaymentMethod(name, isCash, sortOrder));
        }

        public Result<bool> Update(string name, bool isCash, int sortOrder)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<bool>.Failure("اسم طريقة الدفع مطلوب.");

            Name = name.Trim();
            IsCash = isCash;
            SortOrder = sortOrder;
            return Result<bool>.Success(true);
        }

        /// <summary>
        /// Methods are deactivated rather than deleted: past movements still point at
        /// them, and deleting would break the per-method split of a closed session.
        /// </summary>
        public void SetActive(bool isActive) => IsActive = isActive;
    }
}
