using System;

namespace Application.DTOs
{
    /// <summary>Returned before recording a payment so the UI can show due vs. actual.</summary>
    public record PaymentDueInfoDto(
        int StudentId,
        string StudentName,
        int GroupId,
        string GroupName,
        int Year,
        int Month,
        decimal SessionFees,
        decimal DiscountPct,
        bool IsScholarship,
        decimal DueAmount,
        decimal PaidAmount,
        decimal Balance
    );

    /// <summary>One row in the Outstanding Payments tab.</summary>
    public record OutstandingRecordDto(
        int StudentId,
        string StudentName,
        int GroupId,
        string GroupName,
        string SubjectName,
        string GradeName,
        int Year,
        int Month,
        decimal DueAmount,
        decimal PaidAmount,
        decimal Balance,
        DateTime MonthDueDate,
        bool IsLate
    );
}