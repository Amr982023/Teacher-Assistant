using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IPaymentService
    {
        /// <summary>New signature — a payment is always recorded against a specific group.</summary>
        Task<Result<Payment>> CreateAsync(int studentId, int groupId, int performedByUserId, decimal amount, int year, int month, string? comment = null, int? paymentMethodId = null);

        /// <summary>
        /// Collects the remaining balance of an existing payment (partial payments).
        /// Adds to the same billing row and writes a new cash movement dated today.
        /// </summary>
        Task<Result<Payment>> SettleAsync(int paymentId, decimal amount, int? paymentMethodId, int performedByUserId, string? comment = null);

        Task<Result<Payment>> GetByIdAsync(int id);
        Task<Result<IEnumerable<Payment>>> GetByStudentAsync(int studentId);
        Task<Result<IEnumerable<Payment>>> GetAllAsync();
        Task<Result<bool>> DeleteAsync(int id, int? performedByUserId = null);

        /// <summary>Due vs. paid vs. balance for one student/group/year/month — used by the payment form.</summary>
        Task<Result<PaymentDueInfoDto>> GetDueInfoAsync(int studentId, int groupId, int year, int month);

        /// <summary>Outstanding balances across (by default) active groups only.</summary>
        Task<Result<IEnumerable<OutstandingRecordDto>>> GetOutstandingAsync(int? year, int? month, int? groupId, bool onlyActiveGroups = true);

        // ---------- Legacy methods kept so existing call sites keep compiling ----------
        // Both are now ambiguous without a group (a student can be in several groups), so they
        // sum/scan across ALL of the student's groups for the current year. Prefer GetDueInfoAsync
        // (per group) or GetOutstandingAsync for anything new — see INTEGRATION_NOTES.

        /// <summary>Sums payments for a student across ALL their groups, current year, given month.</summary>
        Task<Result<decimal>> GetTotalPaidAsync(int studentId, int month);

        /// <summary>Students with an outstanding balance in ANY active group for the given month (current year).</summary>
        Task<Result<IEnumerable<Student>>> GetUnpaidStudentsAsync(int month);
    }
}