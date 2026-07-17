using Domain.Common;

namespace Domain.Models
{
    public class ExamResult : BaseEntity<int>
    {
        public Exam Exam { get; private set; }
        public Student Student { get; private set; }
        public ExamStatus Status { get; private set; }
        public int Result { get; private set; }
        public bool ExceptFullMark { get; private set; }
        public int AttemptNumber { get; private set; }

        // Exempted results always count as passed; otherwise compare against the exam's pass percentage
        public bool IsPassed =>
            ExceptFullMark || Result >= (decimal)Exam.FullMark * Exam.PassPercentage / 100m;

        private ExamResult() { }

        private ExamResult(Exam exam, Student student, ExamStatus status, int result, bool exceptFullMark, int attemptNumber)
        {
            Exam = exam;
            Student = student;
            Status = status;
            Result = result;
            ExceptFullMark = exceptFullMark;
            AttemptNumber = attemptNumber;
        }

        public static Result<ExamResult> Create(
            Exam exam, Student student, ExamStatus status, int result, bool exceptFullMark, int attemptNumber = 1)
        {
            if (exam == null || student == null || status == null)
                return Result<ExamResult>.Failure("Invalid exam result data");
            if (result < 0)
                return Result<ExamResult>.Failure("Result cannot be negative");
            if (result > exam.FullMark && !exceptFullMark)
                return Result<ExamResult>.Failure("Result cannot exceed the exam's full mark.");

            return Result<ExamResult>.Success(new ExamResult(exam, student, status, result, exceptFullMark, attemptNumber));
        }

        // Makes the existing result editable in-place (used by PUT /exam-results/{id})
        public Result<bool> UpdateScore(ExamStatus status, int result, bool exceptFullMark)
        {
            if (status is null)
                return Result<bool>.Failure("Invalid status.");
            if (result < 0)
                return Result<bool>.Failure("Result cannot be negative");
            if (result > Exam.FullMark && !exceptFullMark)
                return Result<bool>.Failure("Result cannot exceed the exam's full mark.");

            Status = status;
            Result = result;
            ExceptFullMark = exceptFullMark;
            return Result<bool>.Success(true);
        }
    }
}