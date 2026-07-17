using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IExamService
    {
        Task<Result<Exam>> CreateAsync(int groupId, string name, int fullMark, int passPercentage, DateTime examDate);
        Task<Result<Exam>> GetByIdAsync(int id);
        Task<Result<PagedResult<ExamDto>>> GetPagedAsync(ExamFilterRequest filter);
        Task<Result<IEnumerable<int>>> GetAvailableYearsAsync();
        Task<Result<IEnumerable<ExamRankingEntryDto>>> GetRankingAsync(int examId);
        Task<Result<bool>> DeleteAsync(int id);
    }
}
