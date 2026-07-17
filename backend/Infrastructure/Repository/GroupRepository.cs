using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repository
{
    public class GroupRepository
     : GenericRepository<Group>, IGroup
    {
        public GroupRepository(CenterDbContext context)
            : base(context)
        {
        }

        public async Task<Group?> GetWithSessionsAsync(int groupId)
        {
            return await _dbSet
                .Include("_sessions")
                .FirstOrDefaultAsync(g => g.Id == groupId);
        }
        public async Task<IEnumerable<Group>> GetByGradeAsync(int subjectGradeHandlerId)
        {
            return await _dbSet
                .Where(g => EF.Property<int>(g, "SubjectGradeHandlerId") == subjectGradeHandlerId)
                .Include(g => g.SubjectGrade).ThenInclude(sg => sg.Subject)
                .Include(g => g.SubjectGrade).ThenInclude(sg => sg.Grade)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }
        public async Task<IEnumerable<Group>> GetByStudentWithDetailsAsync(int studentId)
        {
            return await _dbSet
                .Where(g =>
                    _context.Set<StudentGroupAggregation>()
                        .Any(sga =>
                            EF.Property<int>(sga, "StudentId") == studentId &&
                            EF.Property<int>(sga, "GroupId") == g.Id)).Include(g => g.SubjectGrade).ThenInclude(sg => sg.Grade)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }
        public async Task<Group?> GetWithSubjectGradeDetailsAsync(int groupId)
        {
            return await _dbSet
                .Include(g => g.SubjectGrade)
                    .ThenInclude(sg => sg.Subject)
                .Include(g => g.SubjectGrade)
                    .ThenInclude(sg => sg.Grade)
                .FirstOrDefaultAsync(g => g.Id == groupId);
        }
        public async Task<IEnumerable<Group>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(g => g.SubjectGrade)
                    .ThenInclude(sg => sg.Subject)
                .Include(g => g.SubjectGrade)
                    .ThenInclude(sg => sg.Grade)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Server-side filtering for the Groups page: status (active/inactive), the year the
        /// group's first session falls in, grade, and subject.
        /// </summary>
        public async Task<IEnumerable<Group>> GetFilteredAsync(bool? isActive, int? year, int? gradeId, int? subjectId)
        {
            var query = _dbSet
                .Include(g => g.SubjectGrade).ThenInclude(sg => sg.Subject)
                .Include(g => g.SubjectGrade).ThenInclude(sg => sg.Grade)
                .AsQueryable();

            if (isActive.HasValue)
                query = query.Where(g => g.IsActive == isActive.Value);
            if (year.HasValue)
                query = query.Where(g => g.FirstSessionDate.Year == year.Value);
            if (gradeId.HasValue)
                query = query.Where(g => g.SubjectGrade.GradeId == gradeId.Value);
            if (subjectId.HasValue)
                query = query.Where(g => g.SubjectGrade.SubjectId == subjectId.Value);

            return await query.OrderBy(g => g.Name).ToListAsync();
        }
    }
}