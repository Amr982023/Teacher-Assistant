using System;
using System.Collections.Generic;
using Domain.Common;
namespace Domain.Models
{
    public class Group : BaseEntity<int>
    {
        public string Name { get; private set; }
        public int SubjectGradeHandlerId { get; private set; }
        public SubjectGradeHandler SubjectGrade { get; private set; }
        public DateTime FirstSessionDate { get; private set; }
        public bool IsActive { get; private set; } = true;
        public DateTime? DeactivatedAt { get; private set; }
        private readonly List<ClassSession> _sessions = new();
        public IReadOnlyCollection<ClassSession> Sessions => _sessions;
        private Group() { }
        private Group(string name, SubjectGradeHandler handler, DateTime date)
        {
            Name = name;
            SubjectGrade = handler;
            SubjectGradeHandlerId = handler.Id;
            FirstSessionDate = date;
            IsActive = true;
        }
        public static Result<Group> Create(string name, SubjectGradeHandler handler, DateTime firstSession)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<Group>.Failure("Group name required");
            return Result<Group>.Success(new Group(name, handler, firstSession));
        }
        public void Update(string name, SubjectGradeHandler handler, DateTime firstSessionDate)
        {
            Name = name;
            SubjectGrade = handler;
            SubjectGradeHandlerId = handler.Id;
            FirstSessionDate = firstSessionDate;
        }

        /// <summary>Reactivates the group. Clears DeactivatedAt so outstanding tracking resumes.</summary>
        public void Activate()
        {
            IsActive = true;
            DeactivatedAt = null;
        }

        /// <summary>
        /// Deactivates the group. DeactivatedAt is used as the upper bound for outstanding-payment
        /// tracking: months after this date are not tracked as due for this group.
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
            DeactivatedAt = DateTime.UtcNow;
        }
    }
}