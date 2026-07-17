// Api/Controllers/AttendanceController.cs
using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class AttendanceController : ApiControllerBase
    {
        private readonly IAttendanceService _attendance;
        public AttendanceController(IAttendanceService attendance) => _attendance = attendance;

        [HttpGet("session/{sessionId:int}")]
        [RequirePermission(Permissions.ViewAttendance)]
        public async Task<IActionResult> GetForSession(int sessionId)
            => FromResult(await _attendance.GetForSessionAsync(sessionId));

        [HttpPost("session/{sessionId:int}/mark/{studentId:int}")]
        [RequirePermission(Permissions.ManageAttendance)]
        public async Task<IActionResult> MarkPresent(int sessionId, int studentId)
            => FromResult(await _attendance.MarkPresentAsync(sessionId, studentId));

        [HttpPost("session/{sessionId:int}/revert/{studentId:int}")]
        [RequirePermission(Permissions.ManageAttendance)]
        public async Task<IActionResult> MarkAbsent(int sessionId, int studentId)
            => FromResult(await _attendance.MarkAbsentAsync(sessionId, studentId));

        [HttpPost("session/{sessionId:int}/notify-absent")]
        [RequirePermission(Permissions.ManageAttendance)]
        public async Task<IActionResult> NotifyAbsent(int sessionId, [FromQuery] bool sendEmail = false, [FromQuery] bool sendWhatsApp = false)
            => FromResult(await _attendance.NotifyAbsentAsync(sessionId, sendEmail, sendWhatsApp));

        [HttpPost("session/{sessionId:int}/notify-present")]
        [RequirePermission(Permissions.ManageAttendance)]
        public async Task<IActionResult> NotifyPresent(int sessionId, [FromQuery] bool sendEmail = false, [FromQuery] bool sendWhatsApp = false)
            => FromResult(await _attendance.NotifyPresentAsync(sessionId, sendEmail, sendWhatsApp));
    }
}