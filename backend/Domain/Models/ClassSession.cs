using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Models
{
    public class ClassSession : BaseEntity<int>
    {
        public int SessionNumber { get; private set; }
        public Group Group { get; private set; }
        public DateTime SessionDateTime { get; private set; }
        public SessionStatus Status { get; private set; }

        private ClassSession() { }

        private ClassSession(Group group, int number, DateTime date, SessionStatus status)
        {
            Group = group;
            SessionNumber = number;
            SessionDateTime = date;
            Status = status;
        }

        public static Result<ClassSession> Create(Group group, int number, DateTime date, SessionStatus status)
        {
            // Ensure we're comparing UTC times
            // If the DateTime is unspecified (from JSON), treat it as local and convert to UTC
            DateTime utcDate = date.Kind switch
            {
                DateTimeKind.Utc => date,
                DateTimeKind.Local => date.ToUniversalTime(),
                _ => DateTime.SpecifyKind(date, DateTimeKind.Local).ToUniversalTime() // Unspecified: assume local
            };

            // Compare with current UTC time
            if (utcDate < DateTime.UtcNow)
                return Result<ClassSession>.Failure("Session date must be in the future");

            return Result<ClassSession>.Success(
                new ClassSession(group, number, date, status));
        }
    }

}
