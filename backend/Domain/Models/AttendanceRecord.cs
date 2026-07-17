using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Models
{
   

    public class AttendanceRecord : BaseEntity<int>
    {
        public Student Student { get; private set; }
        public ClassSession ClassSession { get; private set; }
        public AttendanceStatus Status { get; private set; }
        public DateTime? MarkedAt { get; private set; }
        public bool NotificationSent { get; private set; }
        public DateTime? NotificationSentAt { get; private set; }

        private AttendanceRecord() { }

        private AttendanceRecord(Student student, ClassSession session)
        {
            Student = student;
            ClassSession = session;
            Status = AttendanceStatus.Absent;
        }

        public static Result<AttendanceRecord> Create(Student student, ClassSession session)
        {
            if (student is null)
                return Result<AttendanceRecord>.Failure("Student required.");
            if (session is null)
                return Result<AttendanceRecord>.Failure("Class session required.");

            return Result<AttendanceRecord>.Success(new AttendanceRecord(student, session));
        }

        public void MarkPresent()
        {
            Status = AttendanceStatus.Present;
            MarkedAt = DateTime.UtcNow;
        }

        // "revert" — puts the student back to absent and clears any prior notification flag
        public void MarkAbsent()
        {
            Status = AttendanceStatus.Absent;
            MarkedAt = null;
            NotificationSent = false;
            NotificationSentAt = null;
        }

        public void MarkNotificationSent()
        {
            NotificationSent = true;
            NotificationSentAt = DateTime.UtcNow;
        }
    }
    }
