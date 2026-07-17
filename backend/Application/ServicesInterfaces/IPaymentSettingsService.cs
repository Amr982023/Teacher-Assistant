using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IPaymentSettingsService
    {
        Task<Result<PaymentSettings>> GetAsync();
        Task<Result<PaymentSettings>> UpdateAsync(int dueDays);
    }
}
