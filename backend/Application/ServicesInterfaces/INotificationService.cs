using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    /// <summary>
    /// Delivers a notification through e-mail first, then WhatsApp (each
    /// channel independently toggleable), and writes a NotificationLog row
    /// per recipient per channel so delivery can be audited from the front-end.
    /// </summary>
    public interface INotificationService
    {
        // add to INotificationService
        Task SendAttendanceMarkedAsync(int attendanceRecordId);
        Task<int> SendExamResultsBulkAsync(int examId, bool sendEmail, bool sendWhatsApp);
        Task<NotifyResultDto> SendAbsenceNotifyAsync(ClassSession session, IEnumerable<AttendanceRecord> absentRecords, bool sendEmail, bool sendWhatsApp);
        Task<NotifyResultDto> SendAttendanceNotifyAllAsync(ClassSession session, IEnumerable<AttendanceRecord> presentRecords, bool sendEmail, bool sendWhatsApp);
        Task SendPaymentReceivedAsync(int paymentId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendExamResultPublishedAsync(int examResultId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendEnrollmentConfirmedAsync(int studentId, int groupId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendSessionCancelledAsync(int sessionId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendCustomAsync(SendCustomNotificationRequest request);

        Task<IEnumerable<NotificationSettingDto>> GetSettingsAsync();
        Task UpdateSettingAsync(string key, bool enabled);
        Task<DigestSettingDto> GetDigestSettingAsync();
        Task UpdateDigestSettingAsync(UpdateDigestSettingRequest request);
        Task<DigestSendResultDto> SendDigestsNowAsync(bool sendEmail, bool sendWhatsApp, string sendTo, int? groupId, List<int>? studentIds);
        Task<PagedResultDto<NotificationLogDto>> GetLogsAsync(int page = 1, int pageSize = 20);


    }
}
