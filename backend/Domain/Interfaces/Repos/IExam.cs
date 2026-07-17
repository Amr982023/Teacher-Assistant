using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IExam : IGeneric<Exam>
    {
        Task<IEnumerable<Exam>> GetByGroupAsync(int groupId);
        Task<(IEnumerable<Exam> Items, int Total)> GetPagedAsync(int? groupId, int? year, int page, int pageSize);
        Task<IEnumerable<int>> GetDistinctYearsAsync();
    }

}
