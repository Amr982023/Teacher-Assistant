using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public record SendCustomNotificationRequest(
        string Message,
        string SendTo,              // "group" | "specific" | "all"
        int? GroupId,
        List<int>? StudentIds,
        bool SendEmail = true,
        bool SendWhatsApp = true);

    public record UpdateNotificationSettingRequest(bool Enabled);
    public record NotificationLogDto(
        int Id, int? StudentId, string? StudentName, string EventType,
        string Channel, string Status, DateTime CreatedAt);

    public record NotificationSettingDto(string Key, string DisplayName, bool Enabled);

    public record PagedResultDto<T>(List<T> Items, int TotalCount, int Page, int PageSize);
}
