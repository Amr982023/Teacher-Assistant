using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repository
{
    public class AttendanceRepository : GenericRepository<AttendanceRecord>, IAttendanceRepository
    {
        private readonly CenterDbContext _db;
        public AttendanceRepository(CenterDbContext db) : base(db) => _db = db;

        public async Task<IEnumerable<AttendanceRecord>> GetBySessionAsync(int sessionId)
        {
            return await _db.AttendanceRecords
                .Include(a => a.Student)
                .Include(a => a.ClassSession).ThenInclude(s => s.Group)
                .Where(a => a.ClassSession.Id == sessionId)
                .OrderBy(a => a.Student.FirstName)
                .ToListAsync();
        }

        public async Task<AttendanceRecord?> GetByStudentAndSessionAsync(int studentId, int sessionId)
        {
            return await _db.AttendanceRecords
                .Include(a => a.Student)
                .Include(a => a.ClassSession).ThenInclude(s => s.Group)
                .FirstOrDefaultAsync(a => a.Student.Id == studentId && a.ClassSession.Id == sessionId);
        }

        public async Task<bool> TrySaveNewAsync(AttendanceRecord record)
        {
            await _db.AttendanceRecords.AddAsync(record);

            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                // Lost the race — another request already inserted this Student/ClassSession pair.
                _db.Entry(record).State = EntityState.Detached;
                return false;
            }
        }
        public async Task<IEnumerable<AttendanceRecord>> GetByStudentSinceAsync(int studentId, DateTime since)
        {
            return await _db.AttendanceRecords
                .Include(a => a.ClassSession).ThenInclude(s => s.Group)
                .Where(a => a.Student.Id == studentId && a.ClassSession.SessionDateTime >= since)
                .OrderBy(a => a.ClassSession.SessionDateTime)
                .ToListAsync();
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sql &&
                   (sql.Number == 2601 || sql.Number == 2627); // duplicate key / unique constraint
        }
    }
}