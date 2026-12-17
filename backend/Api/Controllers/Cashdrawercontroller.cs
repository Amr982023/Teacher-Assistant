using System;
using System.Threading.Tasks;
using Api.Security;
using Application.DTOs;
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

        [HttpGet("sessions/current")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetCurrentSession()
        {
            var result = await _cashDrawer.GetCurrentSessionAsync();
            if (!result.IsSuccess)
                return NotFound(new { message = result.ErrorMessage });

            return Ok(result.Value);
        }

        [HttpPost("sessions/open")]
        [RequirePermission(Permissions.ManageCashDrawer)]
        public async Task<IActionResult> OpenSession([FromBody] OpenDrawerSessionRequest? request)
            => FromResult(await _cashDrawer.OpenSessionAsync(CurrentUserId, request?.Notes));

        [HttpPost("sessions/{id:int}/close")]
        [RequirePermission(Permissions.ManageCashDrawer)]
        public async Task<IActionResult> CloseSession(int id, [FromBody] CloseDrawerSessionRequest request)
            => FromResult(await _cashDrawer.CloseSessionAsync(CurrentUserId, id, request.CountedCash, request.Notes));

        [HttpGet("sessions")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetSessions([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => FromResult(await _cashDrawer.GetSessionsAsync(page, pageSize));

        [HttpGet("sessions/{id:int}")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetSession(int id)
            => FromResult(await _cashDrawer.GetSessionAsync(id));

        [HttpGet("summary")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetSummary([FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
            => FromResult(await _cashDrawer.GetSummaryAsync(from, to));

        [HttpGet("ledger")]
        [RequirePermission(Permissions.ViewCashDrawer)]
        public async Task<IActionResult> GetLedger(
            [FromQuery] DateOnly? from, [FromQuery] DateOnly? to,
            [FromQuery] int? methodId, [FromQuery] int? sessionId,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
            => FromResult(await _cashDrawer.GetLedgerAsync(from, to, methodId, sessionId, page, pageSize));

        [HttpPost("manual")]
        [RequirePermission(Permissions.ManageCashDrawer)]
        public async Task<IActionResult> AddManual([FromBody] CashManualEntryRequest request)
        {
            if (!Enum.TryParse<CashDirection>(request.Direction, ignoreCase: true, out var direction))
                return BadRequest(new { message = "الاتجاه يجب أن يكون In أو Out." });

            var result = await _cashDrawer.AddManualAsync(
                direction, request.Amount, request.Note, request.PaymentMethodId, CurrentUserId);

            return FromResult(result);
        }
    }
}
