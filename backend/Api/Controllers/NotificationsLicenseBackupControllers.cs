using Api.Security;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/notifications")]
    public class NotificationsController : ApiControllerBase
    {
        private readonly INotificationService _notifications;
        public NotificationsController(INotificationService notifications) => _notifications = notifications;

        [HttpGet("logs")]
        [RequirePermission(Permissions.ViewNotifications)]
        public async Task<IActionResult> GetLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _notifications.GetLogsAsync(page, pageSize));

        [HttpGet("settings")]
        [RequirePermission(Permissions.ManageNotificationSettings)]
        public async Task<IActionResult> GetSettings() => Ok(await _notifications.GetSettingsAsync());

        [HttpPut("settings/{key}")]
        [RequirePermission(Permissions.ManageNotificationSettings)]
        public async Task<IActionResult> UpdateSetting(string key, [FromBody] UpdateNotificationSettingRequest request)
        {
            await _notifications.UpdateSettingAsync(key, request.Enabled);
            return Ok();
        }

        [HttpPost("send")]
        [RequirePermission(Permissions.SendNotifications)]
        public async Task<IActionResult> SendCustom([FromBody] SendCustomNotificationRequest request)
        {
            await _notifications.SendCustomAsync(request);
            return Ok();
        }

        [HttpGet("digest-settings")]
        [RequirePermission(Permissions.ManageNotificationSettings)]
        public async Task<IActionResult> GetDigestSettings() => Ok(await _notifications.GetDigestSettingAsync());

        [HttpPut("digest-settings")]
        [RequirePermission(Permissions.ManageNotificationSettings)]
        public async Task<IActionResult> UpdateDigestSettings([FromBody] UpdateDigestSettingRequest request)
        {
            await _notifications.UpdateDigestSettingAsync(request);
            return Ok();
        }

        [HttpPost("digests/send-now")]
        [RequirePermission(Permissions.SendNotifications)]
        public async Task<IActionResult> SendDigestsNow([FromBody] SendDigestsRequest request)
     => Ok(await _notifications.SendDigestsNowAsync(
         request.SendEmail, request.SendWhatsApp, request.SendTo, request.GroupId, request.StudentIds));
    }
    [Route("api/license")]
    public class LicenseController : ApiControllerBase
    {
        private readonly ILicenseService _license;
        public LicenseController(ILicenseService license) => _license = license;

        public record ActivateRequest(string SerialKey);

        /// <summary>Always reachable, even when unlicensed, so the app can show
        /// the activation screen and let the user enter a key.</summary>
        [HttpGet("status")]
        [AllowAnonymous]
        public IActionResult Status() => Ok(new LicenseStatusDto(_license.IsActivated(), _license.GetMachineFingerprint()));

        [HttpPost("activate")]
        [RequirePermission(Permissions.ManageLicense)]
        public IActionResult Activate([FromBody] ActivateRequest request)
        {
            var ok = _license.ValidateAndActivate(request.SerialKey);
            return ok ? Ok(new LicenseStatusDto(true, _license.GetMachineFingerprint()))
                      : BadRequest(new { message = "Invalid serial key for this machine." });
        }
    }

    [Route("api/backup")]
    public class BackupController : ApiControllerBase
    {
        private readonly IDatabaseBackupService _backup;
        public BackupController(IDatabaseBackupService backup) => _backup = backup;

        [HttpGet]
        [RequirePermission(Permissions.ManageBackup)]
        public IActionResult List() => Ok(_backup.ListBackups());

        [HttpPost("run")]
        [RequirePermission(Permissions.ManageBackup)]
        public async Task<IActionResult> RunNow()
        {
            var path = await _backup.CreateBackupAsync();
            return string.IsNullOrEmpty(path)
                ? Ok(new { message = "Skipped — a backup already ran recently." })
                : Ok(new { message = "Backup created.", path });
        }
    }
}
