using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class CashTransactionRepository : ICashTransactionRepository
    {
        private readonly CenterDbContext _context;
        public CashTransactionRepository(CenterDbContext context) => _context = context;

        public async Task<CashTransaction?> GetByIdAsync(int id) =>
            await _context.CashTransactions.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<CashTransaction>> GetAllAsync() =>
            await _context.CashTransactions.ToListAsync();

        public async Task<IEnumerable<CashTransaction>> FindAsync(Expression<Func<CashTransaction, bool>> predicate) =>
            await _context.CashTransactions.Where(predicate).ToListAsync();

        public async Task AddAsync(CashTransaction transaction) =>
            await _context.CashTransactions.AddAsync(transaction);
    }
}