using System.Threading.Tasks;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;
namespace Application.Services
{
    public class PaymentSettingsService : IPaymentSettingsService
    {
        private readonly IUnitOfWork _uow;
        public PaymentSettingsService(IUnitOfWork uow) => _uow = uow;

        public async Task<Result<PaymentSettings>> GetAsync()
        {
            var settings = await _uow.PaymentSettings.GetSingletonAsync();
            if (settings is null)
            {
                var created = PaymentSettings.Create(7);
                await _uow.PaymentSettings.AddAsync(created.Value!);
                await _uow.SaveChangesAsync();
                return Result<PaymentSettings>.Success(created.Value!);
            }
            return Result<PaymentSettings>.Success(settings);
        }

        public async Task<Result<PaymentSettings>> UpdateAsync(int dueDays)
        {
            var existing = await GetAsync();
            if (!existing.IsSuccess)
                return existing;
            existing.Value!.Update(dueDays);
            await _uow.PaymentSettings.UpdateAsync(existing.Value!);
            await _uow.SaveChangesAsync();
            return Result<PaymentSettings>.Success(existing.Value!);
        }
    }
}