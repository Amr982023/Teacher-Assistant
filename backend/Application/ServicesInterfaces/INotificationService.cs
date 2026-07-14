using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.ServicesInterfaces
{
    /// <summary>
    /// Delivers a notification through e-mail first, then WhatsApp (each
    /// channel independently toggleable), and writes a NotificationLog row
    /// per recipient per channel so delivery can be audited from the front-end.
    /// </summary>
    public interface INotificationService
    {
        Task SendPaymentReceivedAsync(int paymentId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendExamResultPublishedAsync(int examResultId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendEnrollmentConfirmedAsync(int studentId, int groupId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendSessionCancelledAsync(int sessionId, bool sendEmail = true, bool sendWhatsApp = true);
        Task SendCustomAsync(SendCustomNotificationRequest request);

        Task<IEnumerable<NotificationSettingDto>> GetSettingsAsync();
        Task UpdateSettingAsync(string key, bool enabled);
        Task<IEnumerable<NotificationLogDto>> GetLogsAsync(int take = 100);
    }
}
