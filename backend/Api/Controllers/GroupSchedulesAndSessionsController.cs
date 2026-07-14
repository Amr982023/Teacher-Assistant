using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/group-schedules")]
    public class GroupSchedulesController : ApiControllerBase
    {
        private readonly IGroupScheduleService _schedules;
        public GroupSchedulesController(IGroupScheduleService schedules) => _schedules = schedules;

        public record CreateScheduleRequest(int GroupId, DayOfWeek Day, TimeSpan Time);

        [HttpGet("by-group/{groupId:int}")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetByGroup(int groupId) => FromResult(await _schedules.GetByGroupAsync(groupId));

        [HttpPost]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Create([FromBody] CreateScheduleRequest r)
            => FromResult(await _schedules.CreateAsync(r.GroupId, r.Day, r.Time));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _schedules.DeleteAsync(id));
    }

    [Route("api/sessions")]
    public class ClassSessionsController : ApiControllerBase
    {
        private readonly IClassSessionService _sessions;
        private readonly INotificationService _notifications;

        public ClassSessionsController(IClassSessionService sessions, INotificationService notifications)
        {
            _sessions = sessions;
            _notifications = notifications;
        }

        public record CreateSessionRequest(int GroupId, int SessionNumber, DateTime SessionDateTime, int StatusId);

        [HttpGet]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetAll() => FromResult(await _sessions.GetAllAsync());

        [HttpGet("upcoming")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetUpcoming([FromQuery] DateTime? from)
            => FromResult(await _sessions.GetUpcomingAsync(from ?? DateTime.UtcNow));

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _sessions.GetWithGroupAsync(id));

        [HttpPost]
        [RequirePermission(Permissions.ManageSessions)]
        public async Task<IActionResult> Create([FromBody] CreateSessionRequest r)
        {
            var result = await _sessions.CreateAsync(r.GroupId, r.SessionNumber, r.SessionDateTime, r.StatusId);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPost("{id:int}/cancel-notify")]
        [RequirePermission(Permissions.ManageSessions)]
        public async Task<IActionResult> NotifyCancellation(int id, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            await _notifications.SendSessionCancelledAsync(id, sendEmail, sendWhatsApp);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageSessions)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _sessions.DeleteAsync(id));
    }
}
