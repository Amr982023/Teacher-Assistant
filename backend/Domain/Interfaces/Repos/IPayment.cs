using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    // NOTE: adjust the base interface below (IGenericRepository<Payment>) to whatever your
    // existing repo interfaces (e.g. IGroup, ISubjectGradeHandlerRepository) actually extend —
    // I don't have your generic-repository interface's exact namespace.
    public interface IPayment : IGeneric<Payment>
    {
        /// <summary>New signature: due/paid comparisons are always scoped to one group.</summary>
        Task<decimal> GetTotalPaidAsync(int studentId, int groupId, int year, int month);

        Task<IEnumerable<Payment>> GetByStudentAsync(int studentId);
        Task<IEnumerable<Payment>> GetByStudentAndGroupAsync(int studentId, int groupId);

        /// <summary>All payments for a group, optionally narrowed to a year and/or month — used for outstanding calc.</summary>
        Task<IEnumerable<Payment>> GetByGroupAsync(int groupId, int? year = null, int? month = null);
    }
}