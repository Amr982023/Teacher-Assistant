using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public record ExamDto(int Id, int GroupId, string GroupName, string Name, int FullMark, int PassPercentage, DateTime ExamDate);
    public record ExamFilterRequest(int? GroupId, int? Year, int Page = 1, int PageSize = 20);
    public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize);
    public record ExamOverallRankingEntryDto(
    int StudentId,
    string StudentName,
    string? GroupName,
    decimal AverageScorePercent,
    int ExamsCounted,
    int PassCount,
    int Rank);
    public record ExamResultDto(
        int Id, int ExamId, int StudentId, string StudentName, int StatusId, string StatusName,
        int Result, int FullMark, bool ExceptFullMark, bool IsPassed, int AttemptNumber);
    public record UpdateExamResultRequest(int StatusId, int ResultScore, bool ExceptFullMark);
    public record ExamRankingEntryDto(
        int StudentId, string StudentName, int Result, int FullMark, bool IsPassed, int Rank, int AttemptNumber);
    public record OverallRankingEntryDto(
        int StudentId, string StudentName, string GroupName, double AverageScorePercent, int ExamsCounted, int PassCount);
}