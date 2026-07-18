using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class ExamResultService : IExamResultService
    {
        private readonly IUnitOfWork _uow;
        public ExamResultService(IUnitOfWork uow) => _uow = uow;

        public async Task<Result<ExamResult>> GetByIdAsync(int id)
        {
            var result = await _uow.ExamResults.GetByIdAsync(id);
            return result is null
                ? Result<ExamResult>.Failure("Exam result not found.")
                : Result<ExamResult>.Success(result);
        }

        public async Task<Result<IEnumerable<ExamResultDto>>> GetByExamAsync(int examId)
        {
            var results = await _uow.ExamResults.GetByExamAsync(examId);
            return Result<IEnumerable<ExamResultDto>>.Success(results.Select(ToDto));
        }

        public async Task<Result<IEnumerable<ExamResultDto>>> GetByStudentAsync(int studentId)
        {
            var results = await _uow.ExamResults.GetByStudentAsync(studentId);
            return Result<IEnumerable<ExamResultDto>>.Success(results.Select(ToDto));
        }

        public async Task<Result<IEnumerable<ExamOverallRankingEntryDto>>> GetOverallRankingAsync(int? groupId, int? examId, int? year)
        {
            var results = await _uow.ExamResults.GetOverallAsync(groupId, examId, year);

            var ranked = results
                .GroupBy(r => r.Student)
                .Select(studentGroup =>
                {
                    // Best attempt per exam only — a retake doesn't get counted twice in the average.
                    var bestPerExam = studentGroup
                        .GroupBy(r => r.Exam.Id)
                        .Select(g => g.OrderByDescending(r => r.Result).First())
                        .ToList();

                    var examsCounted = bestPerExam.Count;
                    var passCount = bestPerExam.Count(r => r.IsPassed);
                    var avgPercent = examsCounted == 0
                        ? 0m
                        : bestPerExam.Average(r => (decimal)r.Result / r.Exam.FullMark * 100m);

                    return new
                    {
                        studentGroup.Key.Id,
                        studentGroup.Key.FullName,
                        GroupName = bestPerExam.FirstOrDefault()?.Exam.Group?.Name,
                        AveragePercent = Math.Round(avgPercent, 1),
                        ExamsCounted = examsCounted,
                        PassCount = passCount,
                    };
                })
                .OrderByDescending(x => x.AveragePercent)
                .Select((x, i) => new ExamOverallRankingEntryDto(
                    x.Id, x.FullName, x.GroupName, x.AveragePercent, x.ExamsCounted, x.PassCount, i + 1));

            return Result<IEnumerable<ExamOverallRankingEntryDto>>.Success(ranked);
        }

        public async Task<Result<ExamResult>> CreateAsync(int examId, int studentId, int statusId, int resultScore, bool exceptFullMark)
        {
            var exam = await _uow.Exams.GetByIdAsync(examId);
            if (exam is null)
                return Result<ExamResult>.Failure("Exam not found.");

            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null)
                return Result<ExamResult>.Failure("Student not found.");

            // Enrollment is many-to-many via StudentGroupAggregation — check that instead of a direct FK
            var isEnrolled = await _uow.StudentGroupAggregations.AnyAsync(
                a => a.StudentId == studentId && a.GroupId == exam.Group.Id);
            if (!isEnrolled)
                return Result<ExamResult>.Failure("Student is not enrolled in this exam's group.");

            var status = await _uow.ExamStatuses.GetByIdAsync(statusId);
            if (status is null)
                return Result<ExamResult>.Failure("Exam status not found.");

            var existing = await _uow.ExamResults.GetByExamAsync(examId);
            var attemptNumber = existing.Count(r => r.Student.Id == studentId) + 1;

            var created = ExamResult.Create(exam, student, status, resultScore, exceptFullMark, attemptNumber);
            if (!created.IsSuccess)
                return Result<ExamResult>.Failure(created.ErrorMessage!);

            await _uow.ExamResults.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();
            return Result<ExamResult>.Success(created.Value!);
        }

        public async Task<Result<ExamResult>> UpdateAsync(int id, int statusId, int resultScore, bool exceptFullMark)
        {
            var result = await _uow.ExamResults.GetByIdAsync(id);
            if (result is null)
                return Result<ExamResult>.Failure("Exam result not found.");

            var status = await _uow.ExamStatuses.GetByIdAsync(statusId);
            if (status is null)
                return Result<ExamResult>.Failure("Exam status not found.");

            var updated = result.UpdateScore(status, resultScore, exceptFullMark);
            if (!updated.IsSuccess)
                return Result<ExamResult>.Failure(updated.ErrorMessage!);

            await _uow.ExamResults.UpdateAsync(result);
            await _uow.SaveChangesAsync();
            return Result<ExamResult>.Success(result);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var result = await _uow.ExamResults.GetByIdAsync(id);
            if (result is null)
                return Result<bool>.Failure("Exam result not found.");

            await _uow.ExamResults.DeleteAsync(result);
            await _uow.SaveChangesAsync();
            return Result<bool>.Success(true);
        }

        private static ExamResultDto ToDto(ExamResult r) =>
            new(
                r.Id,
                r.Exam?.Id ?? 0,
                r.Student?.Id ?? 0,
                r.Student?.FullName ?? "-",
                r.Status?.Id ?? 0,
                r.Status?.Name ?? "-",
                r.Result,
                r.Exam?.FullMark ?? 0,
                r.ExceptFullMark,
                r.IsPassed,
                r.AttemptNumber);
    }
}