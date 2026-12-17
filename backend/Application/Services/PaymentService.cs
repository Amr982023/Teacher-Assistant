using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;
namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICashDrawerService _cashDrawer;

        public PaymentService(IUnitOfWork uow, ICashDrawerService cashDrawer)
        {
            _uow = uow;
            _cashDrawer = cashDrawer;
        }

        public async Task<Result<Payment>> CreateAsync(
            int studentId, int groupId, int performedByUserId, decimal amount, int year, int month,
            string? comment = null, int? paymentMethodId = null)
        {
            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null)
                return Result<Payment>.Failure("Student not found.");
            var group = await _uow.Groups.GetWithSubjectGradeDetailsAsync(groupId);
            if (group is null)
                return Result<Payment>.Failure("Group not found.");
            var user = await _uow.Users.GetByIdAsync(performedByUserId);
            if (user is null)
                return Result<Payment>.Failure("User (cashier) not found.");

            var methodCheck = await ValidatePaymentMethodAsync(paymentMethodId);
            if (!methodCheck.IsSuccess)
                return Result<Payment>.Failure(methodCheck.ErrorMessage!);

            amount = CashDrawerMath.Round(amount);

            var studentPayments = await _uow.Payments.GetByStudentAsync(studentId);
            var alreadyPaid = studentPayments.Any(p =>
                p.Group.Id == groupId && p.Year == year && p.Month == month);
            if (alreadyPaid)
                return Result<Payment>.Failure(
                    $"يوجد سداد مسجّل بالفعل لـ {student.FirstName} {student.LastName} في هذه المجموعة لشهر {month}/{year}. استخدم «سداد المتبقي» لإضافة مبلغ آخر على نفس الشهر.");

            var result = Payment.Create(student, group, user, amount, year, month, comment);
            if (!result.IsSuccess)
                return Result<Payment>.Failure(result.ErrorMessage!);

            await _uow.Payments.AddAsync(result.Value!);
            await _uow.SaveChangesAsync();

            var drawer = await _cashDrawer.RecordPaymentAsync(
                result.Value!.Id, amount, paymentMethodId, performedByUserId,
                $"تحصيل من {student.FirstName} {student.LastName}", CashTransactionKind.Collection);

            if (!drawer.IsSuccess)
                return Result<Payment>.Failure(
                    $"حُفظت الدفعة #{result.Value.Id} لكن لم تُسجَّل في الصندوق: {drawer.ErrorMessage} أضف حركة يدوية لتغطية الفرق.");

            return Result<Payment>.Success(result.Value!);
        }

        public async Task<Result<Payment>> SettleAsync(
            int paymentId, decimal amount, int? paymentMethodId, int performedByUserId, string? comment = null)
        {
            var methodCheck = await ValidatePaymentMethodAsync(paymentMethodId);
            if (!methodCheck.IsSuccess)
                return Result<Payment>.Failure(methodCheck.ErrorMessage!);

            var rounded = CashDrawerMath.Round(amount);
            if (rounded <= 0)
                return Result<Payment>.Failure("المبلغ يجب أن يكون أكبر من صفر.");

            // The billing row and its cash movement commit inside ONE serializable
            // transaction. Two people settling the same student-month at the same moment
            // cannot both read the old amount and overwrite each other: the second is
            // aborted by the database and retried against the updated row, so the row and
            // the drawer always agree on how much was collected.
            return await _uow.CashTransactions.ExecuteSerializedAsync(async () =>
            {
                var payment = await _uow.Payments.GetByIdAsync(paymentId);
                if (payment is null)
                    return Result<Payment>.Failure("الدفعة غير موجودة.");

                var user = await _uow.Users.GetByIdAsync(performedByUserId);
                if (user is null)
                    return Result<Payment>.Failure("المستخدم غير موجود.");

                var added = payment.AddCollection(rounded, comment);
                if (!added.IsSuccess)
                    return Result<Payment>.Failure(added.ErrorMessage!);

                await _uow.Payments.UpdateAsync(payment);
                await _uow.SaveChangesAsync();

                var drawer = await _cashDrawer.RecordPaymentInOpenTransactionAsync(
                    payment.Id, rounded, paymentMethodId, performedByUserId,
                    $"سداد متبقٍّ للدفعة #{payment.Id}", CashTransactionKind.Settlement);

                if (!drawer.IsSuccess)
                    throw new InvalidOperationException(drawer.ErrorMessage);

                return Result<Payment>.Success(payment);
            });
        }

        private async Task<Result<bool>> ValidatePaymentMethodAsync(int? paymentMethodId)
        {
            if (!paymentMethodId.HasValue)
                return Result<bool>.Success(true);

            var method = await _uow.PaymentMethods.GetByIdAsync(paymentMethodId.Value);
            if (method is null)
                return Result<bool>.Failure("طريقة الدفع غير موجودة.");
            if (!method.IsActive)
                return Result<bool>.Failure("طريقة الدفع موقوفة ولا يمكن استخدامها.");

            return Result<bool>.Success(true);
        }

        public async Task<Result<Payment>> GetByIdAsync(int id)
        {
            var payment = await _uow.Payments.GetByIdAsync(id);
            return payment is null
                ? Result<Payment>.Failure("Payment not found.")
                : Result<Payment>.Success(payment);
        }

        public async Task<Result<IEnumerable<Payment>>> GetByStudentAsync(int studentId)
        {
            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null)
                return Result<IEnumerable<Payment>>.Failure("Student not found.");
            var payments = await _uow.Payments.GetByStudentAsync(studentId);
            return Result<IEnumerable<Payment>>.Success(payments);
        }

        public async Task<Result<IEnumerable<Payment>>> GetAllAsync()
        {
            var payments = await _uow.Payments.GetAllAsync();
            return Result<IEnumerable<Payment>>.Success(payments);
        }

        public async Task<Result<bool>> DeleteAsync(int id, int? performedByUserId = null)
        {
            var payment = await _uow.Payments.GetByIdAsync(id);
            if (payment is null)
                return Result<bool>.Failure("Payment not found.");
            await _uow.Payments.DeleteAsync(payment);
            await _uow.SaveChangesAsync();

            // Put the money back out of the drawer rather than mutating ledger history.
            await _cashDrawer.RecordReversalAsync(
                CashTransactionSource.Payment, id, payment.Amount, performedByUserId,
                $"عكس حذف الدفعة #{id}");

            return Result<bool>.Success(true);
        }

        /// <summary>Computes due/paid/balance for one student in one group/month, for the payment form.</summary>
        public async Task<Result<PaymentDueInfoDto>> GetDueInfoAsync(int studentId, int groupId, int year, int month)
        {
            var group = await _uow.Groups.GetWithSubjectGradeDetailsAsync(groupId);
            if (group is null)
                return Result<PaymentDueInfoDto>.Failure("Group not found.");
            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null)
                return Result<PaymentDueInfoDto>.Failure("Student not found.");

            var enrollment = await _uow.StudentGroupAggregations.GetAsync(studentId, groupId);
            if (enrollment is null)
                return Result<PaymentDueInfoDto>.Failure("Student is not enrolled in this group.");

            var due = ComputeDue(group.SubjectGrade.SessionFees, enrollment.DiscountPct, enrollment.IsScholarship);
            var paid = await _uow.Payments.GetTotalPaidAsync(studentId, groupId, year, month);

            var dto = new PaymentDueInfoDto(
                studentId, student.FirstName + " " + student.LastName,
                groupId, group.Name, year, month,
                group.SubjectGrade.SessionFees, enrollment.DiscountPct, enrollment.IsScholarship,
                due, paid, due - paid);
            return Result<PaymentDueInfoDto>.Success(dto);
        }

        /// <summary>
        /// Outstanding balances across active groups. Tracking for a given student/group starts at
        /// the later of the group's first session month and the student's enrollment month, and
        /// stops at the group's deactivation month (inactive groups are excluded entirely unless a
        /// specific groupId is requested).
        /// </summary>
        public async Task<Result<IEnumerable<OutstandingRecordDto>>> GetOutstandingAsync(
            int? year, int? month, int? groupId, bool onlyActiveGroups = true)
        {
            var allGroups = (await _uow.Groups.GetAllWithDetailsAsync()).ToList();
            var groups = allGroups.Where(g =>
                (!groupId.HasValue || g.Id == groupId.Value) &&
                (!onlyActiveGroups || g.IsActive));

            var settings = await _uow.PaymentSettings.GetSingletonAsync();
            var dueDays = settings?.DueDays ?? 7;

            var results = new List<OutstandingRecordDto>();
            var today = DateTime.UtcNow.Date;

            foreach (var group in groups)
            {
                var enrollments = await _uow.StudentGroupAggregations.GetActiveByGroupAsync(group.Id);
                var payments = (await _uow.Payments.GetByGroupAsync(group.Id, year)).ToList();

                var rangeStart = new DateTime(group.FirstSessionDate.Year, group.FirstSessionDate.Month, 1);
                var rangeEnd = group.DeactivatedAt.HasValue
                    ? new DateTime(group.DeactivatedAt.Value.Year, group.DeactivatedAt.Value.Month, 1)
                    : new DateTime(today.Year, today.Month, 1);

                foreach (var enrollment in enrollments)
                {
                    var studentStart = new DateTime(enrollment.EnrolledAt.Year, enrollment.EnrolledAt.Month, 1);
                    var start = studentStart > rangeStart ? studentStart : rangeStart;
                    if (start > rangeEnd) continue;

                    var due = ComputeDue(group.SubjectGrade.SessionFees, enrollment.DiscountPct, enrollment.IsScholarship);

                    for (var cursor = start; cursor <= rangeEnd; cursor = cursor.AddMonths(1))
                    {
                        if (year.HasValue && cursor.Year != year.Value) continue;
                        if (month.HasValue && cursor.Month != month.Value) continue;

                        var paid = payments
                            .Where(p => p.Student.Id == enrollment.Student.Id && p.Year == cursor.Year && p.Month == cursor.Month)
                            .Sum(p => p.Amount);

                        var balance = due - paid;
                        if (balance <= 0) continue; // fully paid or credit — not outstanding

                        var monthDueDate = new DateTime(cursor.Year, cursor.Month, 1).AddMonths(1).AddDays(-1).AddDays(dueDays);
                        results.Add(new OutstandingRecordDto(
                            enrollment.Student.Id, enrollment.Student.FirstName + " " + enrollment.Student.LastName,
                            group.Id, group.Name,
                            group.SubjectGrade.Subject?.Name ?? "—", group.SubjectGrade.Grade?.Name ?? "—",
                            cursor.Year, cursor.Month, due, paid, balance,
                            monthDueDate, today > monthDueDate));
                    }
                }
            }

            return Result<IEnumerable<OutstandingRecordDto>>.Success(
                results.OrderBy(r => r.GroupName).ThenBy(r => r.Year).ThenBy(r => r.Month));
        }

        private static decimal ComputeDue(decimal sessionFees, decimal discountPct, bool isScholarship)
            => isScholarship ? 0m : sessionFees * (1 - discountPct / 100m);

        // ---------- Legacy methods (see IPaymentService for why these exist) ----------

        public async Task<Result<decimal>> GetTotalPaidAsync(int studentId, int month)
        {
            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null)
                return Result<decimal>.Failure("Student not found.");

            var payments = await _uow.Payments.GetByStudentAsync(studentId);
            var year = DateTime.UtcNow.Year;
            var total = payments.Where(p => p.Year == year && p.Month == month).Sum(p => p.Amount);
            return Result<decimal>.Success(total);
        }

        public async Task<Result<IEnumerable<Student>>> GetUnpaidStudentsAsync(int month)
        {
            var outstanding = await GetOutstandingAsync(DateTime.UtcNow.Year, month, null, true);
            if (!outstanding.IsSuccess)
                return Result<IEnumerable<Student>>.Failure(outstanding.ErrorMessage!);

            var studentIds = outstanding.Value!.Select(o => o.StudentId).Distinct();
            var students = new List<Student>();
            foreach (var id in studentIds)
            {
                var s = await _uow.Students.GetByIdAsync(id);
                if (s is not null) students.Add(s);
            }
            return Result<IEnumerable<Student>>.Success(students);
        }
    }
}