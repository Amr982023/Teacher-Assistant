using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _uow;
        public ExamService(IUnitOfWork uow) => _uow = uow;

        public async Task<Result<Exam>> CreateAsync(int groupId, string name, int fullMark, int passPercentage, DateTime examDate)
        {
            var group = await _uow.Groups.GetByIdAsync(groupId);
            if (group is null)
                return Result<Exam>.Failure("Group not found.");

            var result = Exam.Create(group, name, fullMark, passPercentage, examDate);
            if (!result.IsSuccess)
                return Result<Exam>.Failure(result.ErrorMessage!);

            await _uow.Exams.AddAsync(result.Value!);
            await _uow.SaveChangesAsync();
            return Result<Exam>.Success(result.Value!);
        }

        public async Task<Result<Exam>> GetByIdAsync(int id)
        {
            var exam = await _uow.Exams.GetByIdAsync(id);
            return exam is null ? Result<Exam>.Failure("Exam not found.") : Result<Exam>.Success(exam);
        }

        public async Task<Result<PagedResult<ExamDto>>> GetPagedAsync(ExamFilterRequest filter)
        {
            var (items, total) = await _uow.Exams.GetPagedAsync(filter.GroupId, filter.Year, filter.Page, filter.PageSize);
            var dtos = items.Select(ToDto);
            return Result<PagedResult<ExamDto>>.Success(new PagedResult<ExamDto>(dtos, total, filter.Page, filter.PageSize));
        }

        public async Task<Result<IEnumerable<int>>> GetAvailableYearsAsync()
        {
            var years = await _uow.Exams.GetDistinctYearsAsync();
            return Result<IEnumerable<int>>.Success(years);
        }

        public async Task<Result<IEnumerable<ExamRankingEntryDto>>> GetRankingAsync(int examId)
        {
            var exam = await _uow.Exams.GetByIdAsync(examId);
            if (exam is null)
                return Result<IEnumerable<ExamRankingEntryDto>>.Failure("Exam not found.");

            var results = await _uow.ExamResults.GetByExamAsync(examId);

            // Retakes don't inflate ranking — take each student's best attempt only
            var best = results
                .GroupBy(r => r.Student.Id)
                .Select(g => g.OrderByDescending(r => r.Result).First())
                .OrderByDescending(r => r.Result)
                .ToList();

            var ranked = best.Select((r, i) => new ExamRankingEntryDto(
                r.Student.Id, r.Student.FullName, r.Result, exam.FullMark, r.IsPassed, i + 1, r.AttemptNumber));

            return Result<IEnumerable<ExamRankingEntryDto>>.Success(ranked);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var exam = await _uow.Exams.GetByIdAsync(id);
            if (exam is null)
                return Result<bool>.Failure("Exam not found.");
            await _uow.Exams.DeleteAsync(exam);
            await _uow.SaveChangesAsync();
            return Result<bool>.Success(true);
        }

        private static ExamDto ToDto(Exam e) =>
            new(e.Id, e.Group?.Id ?? 0, e.Group?.Name ?? "-", e.Name, e.FullMark, e.PassPercentage, e.ExamDate);
    }
}