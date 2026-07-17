using System;
using Domain.Common;

namespace Domain.Models
{
    public class Exam : BaseEntity<int>
    {
        public Group Group { get; private set; }
        public string Name { get; private set; }
        public int FullMark { get; private set; }
        public int PassPercentage { get; private set; } = 50;
        public DateTime DateTime { get; private set; }
        public DateTime ExamDate { get; private set; }

        private Exam() { }

        private Exam(Group group, string name, int fullMark, int passPercentage, DateTime examDate)
        {
            Group = group;
            Name = name;
            FullMark = fullMark;
            PassPercentage = passPercentage;
            DateTime = DateTime.UtcNow;
            ExamDate = examDate;
        }

        public static Result<Exam> Create(Group group, string name, int fullMark, int passPercentage, DateTime examDate)
        {
            if (fullMark <= 0)
                return Result<Exam>.Failure("Invalid full mark.");
            if (passPercentage <= 0 || passPercentage > 100)
                return Result<Exam>.Failure("Pass percentage must be between 1 and 100.");
            if (examDate < DateTime.UtcNow.Date)
                return Result<Exam>.Failure("Exam date cannot be in the past.");
            return Result<Exam>.Success(new Exam(group, name, fullMark, passPercentage, examDate));
        }
    }
}