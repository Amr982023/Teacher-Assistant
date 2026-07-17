using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class ExamResultRepository : GenericRepository<ExamResult>, IExamResult
    {
        public ExamResultRepository(CenterDbContext context) : base(context) { }

        public override async Task<ExamResult?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Exam)
                .Include(r => r.Student)
                .Include(r => r.Status)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public override async Task<IEnumerable<ExamResult>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Exam)
                .Include(r => r.Student)
                .Include(r => r.Status)
                .OrderByDescending(r => r.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExamResult>> GetByExamAsync(int examId)
        {
            return await _dbSet
                .Where(r => EF.Property<int>(r, "ExamId") == examId)
                .Include(r => r.Student)
                .Include(r => r.Status)
                .Include(r => r.Exam)
                .OrderByDescending(r => r.Result)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExamResult>> GetByStudentAsync(int studentId)
        {
            return await _dbSet
                .Where(r => EF.Property<int>(r, "StudentId") == studentId)
                .Include(r => r.Exam)
                .Include(r => r.Status)
                .OrderByDescending(r => r.Exam.ExamDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExamResult>> GetOverallAsync(int? groupId, int? examId, int? year)
        {
            var query = _dbSet
                .Include(r => r.Exam).ThenInclude(e => e.Group)
                .Include(r => r.Student)
                .Include(r => r.Status)
                .AsQueryable();

            if (examId.HasValue)
                query = query.Where(r => EF.Property<int>(r, "ExamId") == examId.Value);
            if (groupId.HasValue)
                query = query.Where(r => EF.Property<int>(r.Exam, "GroupId") == groupId.Value);
            if (year.HasValue)
                query = query.Where(r => r.Exam.ExamDate.Year == year.Value);

            return await query.ToListAsync();
        }
    }
}