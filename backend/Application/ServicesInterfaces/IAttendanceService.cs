using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;

namespace Application.ServicesInterfaces
{
    public interface IAttendanceService
    {
        Task<Result<SessionAttendanceDto>> GetForSessionAsync(int sessionId);
        Task<Result<AttendanceDto>> MarkPresentAsync(int sessionId, int studentId);
        Task<Result<AttendanceDto>> MarkAbsentAsync(int sessionId, int studentId);
        Task<Result<NotifyResultDto>> NotifyAbsentAsync(int sessionId, bool sendEmail, bool sendWhatsApp);
        Task<Result<NotifyResultDto>> NotifyPresentAsync(int sessionId, bool sendEmail, bool sendWhatsApp);
    }
}