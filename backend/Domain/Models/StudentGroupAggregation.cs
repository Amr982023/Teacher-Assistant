using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Models
{
    public class StudentGroupAggregation : BaseEntity<int>
    {
        public int StudentId { get; private set; }
        public Student Student { get; private set; }

        public decimal DiscountPct { get; private set; }      // 0-100, applied to SessionFees
        public bool IsScholarship { get; private set; }        // true => due amount is 0 regardless of discount
        public DateTime EnrolledAt { get; private set; }       // used as the lower bound for outstanding tracking
        public string? ScholarshipReason { get; private set; } // optional, shown for audit when IsScholarship


        public int GroupId { get; private set; }
        public Group Group { get; private set; }

        private StudentGroupAggregation() { }

        private StudentGroupAggregation(int studentId, int groupId, decimal discountPct,bool isScholarship , string scholarshipReason)
        {
            StudentId = studentId;
            GroupId = groupId;
            DiscountPct = discountPct;
            IsScholarship = isScholarship;
            ScholarshipReason = scholarshipReason;
        }
        public void SetFinancials(decimal discountPct, bool isScholarship, string? scholarshipReason)
        {
            DiscountPct = discountPct;
            IsScholarship = isScholarship;
            ScholarshipReason = scholarshipReason;
        }

        public static Result<StudentGroupAggregation> Create(
    Student student, Group group, decimal discountPct = 0, bool isScholarship = false, string? scholarshipReason = null)
        {
            if (student == null || group == null)
                return Result<StudentGroupAggregation>
                    .Failure("Invalid student or group");

            if (discountPct < 0 || discountPct > 100)
                return Result<StudentGroupAggregation>.Failure("Discount must be between 0 and 100.");

            var entity = new StudentGroupAggregation(student.Id, group.Id, discountPct, isScholarship, scholarshipReason);
            return Result<StudentGroupAggregation>.Success(entity);
        }
    }

}
