using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;
namespace Domain.Interfaces.Repos
{
    public interface IAttendanceRepository : IGeneric<AttendanceRecord>
    {
        Task<IEnumerable<AttendanceRecord>> GetBySessionAsync(int sessionId);
        Task<IEnumerable<AttendanceRecord>> GetByStudentSinceAsync(int studentId, DateTime since);
        Task<AttendanceRecord?> GetByStudentAndSessionAsync(int studentId, int sessionId);

        // Attempts to persist a newly-created AttendanceRecord. Returns true on success.
        // Returns false (without throwing) if a concurrent request already inserted a
        // record for the same Student/ClassSession pair — callers should re-fetch instead.
        Task<bool> TrySaveNewAsync(AttendanceRecord record);
    }
}