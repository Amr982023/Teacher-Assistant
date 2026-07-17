using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record AttendanceDto(
        int Id,
        int StudentId,
        string StudentName,
        string Status,               // "Present" | "Absent"
        DateTime? MarkedAt,
        bool NotificationSent,
        DateTime? NotificationSentAt);

    public record SessionAttendanceDto(
        int SessionId,
        string GroupName,
        int SessionNumber,
        DateTime SessionDateTime,
        int PresentCount,
        int AbsentCount,
        IEnumerable<AttendanceDto> Records);

    public record NotifyResultDto(int Sent, int Skipped, int Failed);
}
