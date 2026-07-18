using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IExamResultService
    {
        Task<Result<ExamResult>> GetByIdAsync(int id);
        Task<Result<IEnumerable<ExamResultDto>>> GetByExamAsync(int examId);
        Task<Result<IEnumerable<ExamResultDto>>> GetByStudentAsync(int studentId);
        Task<Result<IEnumerable<ExamOverallRankingEntryDto>>> GetOverallRankingAsync(int? groupId, int? examId, int? year);
        Task<Result<ExamResult>> CreateAsync(int examId, int studentId, int statusId, int resultScore, bool exceptFullMark);
        Task<Result<ExamResult>> UpdateAsync(int id, int statusId, int resultScore, bool exceptFullMark);
        Task<Result<bool>> DeleteAsync(int id);
    }
}