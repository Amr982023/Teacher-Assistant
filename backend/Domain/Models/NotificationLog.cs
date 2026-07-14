using System;
using Domain.Common;

namespace Domain.Models
{
    /// <summary>
    /// Audit trail row written for every notification delivery attempt
    /// (one row per channel per recipient), used to power the Notifications
    /// log page in the front-end.
    /// </summary>
    public class NotificationLog : BaseEntity<int>
    {
        public int? StudentId { get; private set; }
        public Student? Student { get; private set; }

        public string EventType { get; private set; } = default!;
        public string Channel { get; private set; } = default!;      // EMAIL | WHATSAPP
        public string Status { get; private set; } = default!;      // SENT | FAILED | SKIPPED
        public string MessageBody { get; private set; } = default!;
        public DateTime CreatedAt { get; private set; }

        private NotificationLog() { }

        public static NotificationLog Create(
            int? studentId, string eventType, string channel, string status, string messageBody)
            => new()
            {
                StudentId = studentId,
                EventType = eventType,
                Channel = channel,
                Status = status,
                MessageBody = messageBody,
                CreatedAt = DateTime.UtcNow
            };
    }
}
