using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public record PaymentMethodDto(int Id, string Name, bool IsCash, bool IsActive, int SortOrder);

    public record CreatePaymentMethodRequest(string Name, bool IsCash, int SortOrder = 0);
    public record UpdatePaymentMethodRequest(string Name, bool IsCash, int SortOrder = 0, bool IsActive = true);

    /// <summary>One ledger line, with everything the drawer page needs to explain it.</summary>
    public record CashTransactionDto(
        int Id,
        DateTime DateTime,
        DateOnly BusinessDate,
        string Direction,
        string Source,
        string Kind,
        decimal Amount,
        decimal BalanceAfter,
        string? Note,
        int? ReferenceId,
        int? PaymentMethodId,
        string PaymentMethodName,
        bool IsCashMethod,
        int? DrawerSessionId,
        int? RecordedByUserId);

    public record CashMethodLineDto(
        int? MethodId, string MethodName, bool IsCash,
        decimal Collected, decimal Refunded, decimal Net, int Count);

    /// <summary>
    /// The drawer summary for a range. Opening comes from everything recorded before the
    /// range, so expected = opening + net of the range, and it always ties out.
    /// </summary>
    public record CashDrawerSummaryDto(
        DateOnly? From,
        DateOnly? To,
        decimal OpeningBalance,
        decimal OpeningCash,
        decimal TotalCollected,
        decimal TotalRefunded,
        decimal TotalManualIn,
        decimal TotalManualOut,
        decimal TotalExpenses,
        decimal NetMovement,
        decimal ExpectedClosingBalance,
        decimal ExpectedCashClosing,
        decimal CurrentBalance,
        int TransactionCount,
        int UnassignedCount,
        IReadOnlyList<CashMethodLineDto> ByMethod);

    public record DrawerSessionDto(
        int Id,
        DateTime OpenedAt,
        string OpenedByName,
        decimal OpeningBalance,
        decimal OpeningCash,
        string Status,
        bool IsAutoOpened,
        DateTime? ClosedAt,
        string? ClosedByName,
        decimal? ExpectedClosing,
        decimal? ExpectedCashClosing,
        decimal? CountedCash,
        decimal? Variance,
        string? Notes,
        string? CloseNotes,
        int TransactionCount,
        decimal Collected,
        decimal PaidOut,
        IReadOnlyList<CashMethodLineDto> ByMethod);

    public record OpenDrawerSessionRequest(string? Notes);
    public record CloseDrawerSessionRequest(decimal CountedCash, string? Notes);

    public record CashManualEntryRequest(string Direction, decimal Amount, string Note, int? PaymentMethodId);

    /// <summary>Body for settling the remaining balance of an existing payment.</summary>
    public record SettlePaymentRequest(decimal Amount, int? PaymentMethodId, string? Comment);
}
