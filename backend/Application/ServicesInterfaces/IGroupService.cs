using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface IGroupService
    {
        Task<Result<Group>> CreateAsync(string name, int subjectGradeHandlerId, DateTime firstSessionDate);
        Task<Result<Group>> UpdateAsync(int id, string name, int subjectGradeHandlerId, DateTime firstSessionDate);
        Task<Result<Group>> ActivateAsync(int id);
        Task<Result<Group>> DeactivateAsync(int id);
        Task<Result<Group>> GetByIdAsync(int id);
        Task<Result<Group>> GetWithSessionsAsync(int id);
        Task<Result<Group>> GetWithSubjectGradeDetailsAsync(int id);
        Task<Result<IEnumerable<Group>>> GetAllAsync();
        Task<Result<IEnumerable<Group>>> GetByGradeAsync(int gradeId);

        /// <summary>Server-side filtering for the Groups page: status, first-session year, grade, subject.</summary>
        Task<Result<IEnumerable<Group>>> GetFilteredAsync(bool? isActive, int? year, int? gradeId, int? subjectId);

        Task<Result<IEnumerable<Group>>> GetByStudentWithDetailsAsync(int studentId);
        Task<Result<bool>> DeleteAsync(int id);
    }
}