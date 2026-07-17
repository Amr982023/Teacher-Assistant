using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IExamResult : IGeneric<ExamResult>
    {
        Task<IEnumerable<ExamResult>> GetByExamAsync(int examId);
        Task<IEnumerable<ExamResult>> GetByStudentAsync(int studentId);
        Task<IEnumerable<ExamResult>> GetOverallAsync(int? groupId, int? examId, int? year);
    }
}