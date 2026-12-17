using System;

namespace Application.DTOs
{
    public record DeductionDto(
        int Id,
        string Name,
        string? Description,
        decimal Amount,
        DateTime DateTime,
        int? StudentId,
        string? StudentName,
        int? GroupId,
        string? GroupName);

}
