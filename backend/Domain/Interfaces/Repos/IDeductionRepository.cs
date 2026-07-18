using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IDeductionRepository
    {
        Task<Deduction?> GetByIdAsync(int id);
        Task<IEnumerable<Deduction>> GetAllAsync();
        Task<IEnumerable<Deduction>> FindAsync(Expression<Func<Deduction, bool>> predicate);
        Task AddAsync(Deduction deduction);
        Task DeleteAsync(Deduction deduction);
    }
}
