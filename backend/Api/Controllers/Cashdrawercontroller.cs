using System;
using System.Threading.Tasks;
using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/cash-drawer")]
    public class CashDrawerController : ApiControllerBase
    {
        private readonly ICashDrawerService _cashDrawer;
        public CashDrawerController(ICashDrawerService cashDrawer) => _cashDrawer = cashDrawer;

        public record ManualEntryRequest(string Direction, decimal Amount, string Note);

        [HttpGet("summary")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
            => FromResult(await _cashDrawer.GetSummaryAsync(from, to));

        [HttpGet("ledger")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetLedger(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => FromResult(await _cashDrawer.GetLedgerAsync(from, to, page, pageSize));

        [HttpPost("manual")]
        [RequirePermission(Permissions.ManageCashDrawer)]
        public async Task<IActionResult> AddManual([FromBody] ManualEntryRequest r)
        {
            if (!Enum.TryParse<CashDirection>(r.Direction, ignoreCase: true, out var direction))
                return BadRequest("Direction must be 'In' or 'Out'.");

            var result = await _cashDrawer.AddManualAsync(direction, r.Amount, r.Note);
            return FromResult(result);
        }
    }
}