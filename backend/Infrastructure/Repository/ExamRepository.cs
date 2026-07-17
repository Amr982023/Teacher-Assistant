using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class ExamRepository : GenericRepository<Exam>, IExam
    {
        public ExamRepository(CenterDbContext context) : base(context) { }

        public override async Task<Exam?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(e => e.Group).FirstOrDefaultAsync(e => e.Id == id);
        }

        public override async Task<IEnumerable<Exam>> GetAllAsync()
        {
            return await _dbSet.Include(e => e.Group).OrderByDescending(e => e.Id).ToListAsync();
        }

        public async Task<IEnumerable<Exam>> GetByGroupAsync(int groupId)
        {
            return await _dbSet
                .Where(e => EF.Property<int>(e, "GroupId") == groupId)
                .Include(e => e.Group)
                .OrderByDescending(e => e.Id)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Exam> Items, int Total)> GetPagedAsync(int? groupId, int? year, int page, int pageSize)
        {
            var query = _dbSet.Include(e => e.Group).AsQueryable();

            if (groupId.HasValue)
                query = query.Where(e => EF.Property<int>(e, "GroupId") == groupId.Value);
            if (year.HasValue)
                query = query.Where(e => e.ExamDate.Year == year.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(e => e.ExamDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<IEnumerable<int>> GetDistinctYearsAsync()
        {
            return await _dbSet
                .Select(e => e.ExamDate.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
        }
    }
}