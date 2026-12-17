using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IDeductionService
    {
        Task<Result<PagedResult<DeductionDto>>> GetPagedAsync(DateTime? from, DateTime? to, int page, int pageSize);
        Task<Result<Deduction>> CreateAsync(string name, string? description, decimal amount, int? studentId, int? groupId, int? paymentMethodId = null, int? performedByUserId = null);
        Task<Result<bool>> DeleteAsync(int id, int? performedByUserId = null);
    }
}
