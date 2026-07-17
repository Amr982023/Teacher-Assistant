using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    // NOTE: same caveat as IPayment.cs — confirm IGenericRepository<Group> matches your actual
    // base repository interface name/namespace.
    public interface IGroup : IGeneric<Group>
    {
        Task<Group?> GetWithSessionsAsync(int groupId);
        Task<Group?> GetWithSubjectGradeDetailsAsync(int groupId);
        Task<IEnumerable<Group>> GetAllWithDetailsAsync();
        Task<IEnumerable<Group>> GetByGradeAsync(int subjectGradeHandlerId);
        Task<IEnumerable<Group>> GetByStudentWithDetailsAsync(int studentId);

        /// <summary>Server-side filtering for the Groups page: status, first-session year, grade, subject.</summary>
        Task<IEnumerable<Group>> GetFilteredAsync(bool? isActive, int? year, int? gradeId, int? subjectId);
    }
}