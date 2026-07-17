using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    // This is the service GroupsController actually injects (IStudentGroupAggregationService),
    // distinct from IEnrollmentAppService shown in your pasted code — update whichever concrete
    // class implements THIS interface (wherever EnrollAsync/UnenrollAsync/GetByGroupAsync live today).
    public interface IStudentGroupAggregationService
    {
        Task<Result<StudentGroupAggregation>> EnrollAsync(
            int studentId, int groupId, decimal discountPct = 0, bool isScholarship = false, string? scholarshipReason = null);
        Task<Result<bool>> UnenrollAsync(int studentId, int groupId);
        Task<Result<IEnumerable<StudentGroupAggregation>>> GetByGroupAsync(int groupId);
    }
}