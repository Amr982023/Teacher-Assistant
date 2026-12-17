using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;

namespace Application.ServicesInterfaces
{
    public interface IPaymentMethodService
    {
        Task<Result<IReadOnlyList<PaymentMethodDto>>> GetAllAsync(bool onlyActive = false);
        Task<Result<PaymentMethodDto>> CreateAsync(CreatePaymentMethodRequest request);
        Task<Result<PaymentMethodDto>> UpdateAsync(int id, UpdatePaymentMethodRequest request);
    }
}
