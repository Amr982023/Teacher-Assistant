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
    public class DeductionRepository : IDeductionRepository
    {
        private readonly CenterDbContext _context;
        public DeductionRepository(CenterDbContext context) => _context = context;

        public async Task<Deduction?> GetByIdAsync(int id) =>
            await _context.Deductions
                .Include(d => d.Student)
                .Include(d => d.Group)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task<IEnumerable<Deduction>> GetAllAsync() =>
            await _context.Deductions
                .Include(d => d.Student)
                .Include(d => d.Group)
                .ToListAsync();

        public async Task<IEnumerable<Deduction>> FindAsync(Expression<Func<Deduction, bool>> predicate) =>
            await _context.Deductions
                .Include(d => d.Student)
                .Include(d => d.Group)
                .Where(predicate)
                .ToListAsync();

        public async Task AddAsync(Deduction deduction) =>
            await _context.Deductions.AddAsync(deduction);

        public Task DeleteAsync(Deduction deduction)
        {
            _context.Deductions.Remove(deduction);
            return Task.CompletedTask;
        }
    }
}