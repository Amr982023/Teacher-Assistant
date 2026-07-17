using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repository
{
    public class PaymentSettingsRepository : GenericRepository<PaymentSettings>, IPaymentSettingsRepository
    {
        public PaymentSettingsRepository(CenterDbContext context) : base(context) { }

        public async Task<PaymentSettings?> GetSingletonAsync()
        {
            return await _dbSet.FirstOrDefaultAsync();
        }
    }
}
