using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class PaymentMethodRepository : GenericRepository<PaymentMethod>, IPaymentMethodRepository
    {
        public PaymentMethodRepository(CenterDbContext context) : base(context) { }

        public async Task<IReadOnlyList<PaymentMethod>> GetOrderedAsync(bool onlyActive = false)
        {
            var query = _dbSet.AsQueryable();
            if (onlyActive) query = query.Where(m => m.IsActive);
            return await query.OrderBy(m => m.SortOrder).ThenBy(m => m.Name).ToListAsync();
        }

        public Task<bool> IsNameTakenAsync(string name, int? excludeId = null)
        {
            var trimmed = (name ?? string.Empty).Trim();
            return _dbSet.AnyAsync(m => m.Name == trimmed && (!excludeId.HasValue || m.Id != excludeId.Value));
        }

        public Task<PaymentMethod?> GetCashMethodAsync()
            => _dbSet.Where(m => m.IsCash && m.IsActive).OrderBy(m => m.SortOrder).FirstOrDefaultAsync();

        public Task<bool> IsUsedAsync(int id)
            => _context.CashTransactions.AnyAsync(t => t.PaymentMethodId == id);
    }
}
