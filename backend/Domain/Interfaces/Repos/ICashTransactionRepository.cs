using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface ICashTransactionRepository
    {
        Task<CashTransaction?> GetByIdAsync(int id);
        Task<IEnumerable<CashTransaction>> GetAllAsync();
        Task<IEnumerable<CashTransaction>> FindAsync(Expression<Func<CashTransaction, bool>> predicate);
        Task AddAsync(CashTransaction transaction);
    }
}
