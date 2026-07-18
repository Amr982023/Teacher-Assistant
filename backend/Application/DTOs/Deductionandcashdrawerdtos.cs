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

    public record CashTransactionDto(
        int Id,
        DateTime DateTime,
        string Direction,      // "In" | "Out"
        string Source,         // "Payment" | "Deduction" | "Manual"
        decimal Amount,
        decimal BalanceAfter,
        string? Note,
        int? ReferenceId);

    public record CashDrawerSummaryDto(
        decimal CurrentBalance,
        decimal TotalIn,
        decimal TotalOut,
        decimal NetForRange,
        int TransactionCount);
}