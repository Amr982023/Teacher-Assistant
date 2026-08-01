using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{

    public record SendDigestsRequest(
    bool SendEmail,
    bool SendWhatsApp,
    string SendTo,           // "all" | "group" | "specific"
    int? GroupId,
    List<int>? StudentIds);
    public record DigestSettingDto(bool Enabled, string Frequency, int HourOfDay, string DayOfWeek, DateTime? LastRunAt);
    public record UpdateDigestSettingRequest(bool Enabled, string Frequency, int HourOfDay, string DayOfWeek);
    public record DigestSendResultDto(int GuardiansNotified, int Skipped, int Failed);
}
