using System;
using Domain.Common;
namespace Domain.Models
{
    public class Payment : BaseEntity<int>
    {
        public Student Student { get; private set; }
        public Group Group { get; private set; }
        public User PerformedBy { get; private set; }
        public decimal Amount { get; private set; }
        public int Year { get; private set; }
        public int Month { get; private set; }
        public DateTime DateTime { get; private set; }

        /// <summary>
        /// Optional reason recorded when the amount paid differs from the computed
        /// due amount for this student/group/month (partial payment, waiver, correction, etc.).
        /// </summary>
        public string? Comment { get; private set; }

        private Payment() { }
        private Payment(Student student, Group group, User user, decimal amount, int year, int month, string? comment)
        {
            Student = student;
            Group = group;
            PerformedBy = user;
            Amount = amount;
            Year = year;
            Month = month;
            Comment = comment;
            DateTime = DateTime.UtcNow;
        }

        public static Result<Payment> Create(
            Student student,
            Group group,
            User user,
            decimal amount,
            int year,
            int month,
            string? comment = null)
        {
            if (amount <= 0)
                return Result<Payment>.Failure("Invalid amount");
            if (month < 1 || month > 12)
                return Result<Payment>.Failure("Invalid month value.");
            if (year < 2000)
                return Result<Payment>.Failure("Invalid year value.");
            return Result<Payment>.Success(
                new Payment(student, group, user, amount, year, month, comment));
        }
        public Result<bool> AddCollection(decimal amount, string? comment = null)
        {
            if (amount <= 0)
                return Result<bool>.Failure("المبلغ يجب أن يكون أكبر من صفر.");

            Amount += amount;

            if (!string.IsNullOrWhiteSpace(comment))
                Comment = comment.Trim();

            return Result<bool>.Success(true);
        }

    }
}