using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repository
{
    public class PaymentRepository
    : GenericRepository<Payment>, IPayment
    {
        public PaymentRepository(CenterDbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Override to include related Group and Student entities for all payments
        /// </summary>
        public override async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Group)
                .Include(p => p.Student)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaidAsync(int studentId, int groupId, int year, int month)
        {
            return await _dbSet
                .Where(p =>
                    EF.Property<int>(p, "StudentId") == studentId &&
                    EF.Property<int>(p, "GroupId") == groupId &&
                    p.Year == year &&
                    p.Month == month)
                .SumAsync(p => p.Amount);
        }

        public async Task<IEnumerable<Payment>> GetByStudentAsync(int studentId)
        {
            return await _dbSet
                .Where(p => EF.Property<int>(p, "StudentId") == studentId)
                .Include(p => p.Group)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetByStudentAndGroupAsync(int studentId, int groupId)
        {
            return await _dbSet
                .Where(p =>
                    EF.Property<int>(p, "StudentId") == studentId &&
                    EF.Property<int>(p, "GroupId") == groupId)
                .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
                .ToListAsync();
        }

        /// <summary>
        /// All payments recorded for a group within a year (optionally a single month), across
        /// every student — used to compute outstanding balances without an N+1 query per student.
        /// </summary>
        public async Task<IEnumerable<Payment>> GetByGroupAsync(int groupId, int? year = null, int? month = null)
        {
            var query = _dbSet
                .Include(p => p.Student)
                .Where(p => EF.Property<int>(p, "GroupId") == groupId);
            if (year.HasValue) query = query.Where(p => p.Year == year.Value);
            if (month.HasValue) query = query.Where(p => p.Month == month.Value);
            return await query.ToListAsync();
        }
    }
}