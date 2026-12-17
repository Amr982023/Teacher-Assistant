using System;
using System.Threading.Tasks;
using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/deductions")]
    public class DeductionsController : ApiControllerBase
    {
        private readonly IDeductionService _deductions;
        public DeductionsController(IDeductionService deductions) => _deductions = deductions;

        public record CreateDeductionRequest(string Name, string? Description, decimal Amount, int? StudentId, int? GroupId, int? PaymentMethodId);

        [HttpGet]
        [RequirePermission(Permissions.ViewDeductions)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => FromResult(await _deductions.GetPagedAsync(from, to, page, pageSize));

        [HttpPost]
        [RequirePermission(Permissions.ManageDeductions)]
        public async Task<IActionResult> Create([FromBody] CreateDeductionRequest r)
        {
            var result = await _deductions.CreateAsync(
                r.Name, r.Description, r.Amount, r.StudentId, r.GroupId, r.PaymentMethodId, CurrentUserId);
            return FromResult(result);
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageDeductions)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _deductions.DeleteAsync(id, CurrentUserId));
    }
}