using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IPaymentMethodRepository : IGeneric<PaymentMethod>
    {
        Task<IReadOnlyList<PaymentMethod>> GetOrderedAsync(bool onlyActive = false);
        Task<bool> IsNameTakenAsync(string name, int? excludeId = null);
        Task<PaymentMethod?> GetCashMethodAsync();
        Task<bool> IsUsedAsync(int id);
    }
}
