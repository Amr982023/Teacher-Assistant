using System.Linq;
using Api.Security;
using Domain.Common.Roles;
using Domain.Interfaces.UOW;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/dashboard")]
    public class DashboardController : ApiControllerBase
    {
        private readonly IUnitOfWork _uow;
        public DashboardController(IUnitOfWork uow) => _uow = uow;

        public record DashboardStatsDto(
            int TotalStudents, int TotalGroups, int TotalUsers,
            int SessionsThisWeek, int UpcomingExams, decimal PaymentsThisMonth);

        [HttpGet("stats")]
        [RequirePermission(Permissions.ViewDashboard)]
        public async Task<IActionResult> GetStats()
        {
            var now = DateTime.UtcNow;
            var weekEnd = now.AddDays(7);
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var students = (await _uow.Students.GetAllAsync()).Count();
            var groups = (await _uow.Groups.GetAllAsync()).Count();
            var users = (await _uow.Users.GetAllAsync()).Count();
            var upcomingSessions = (await _uow.ClassSessions.FindAsync(
                s => s.SessionDateTime >= now && s.SessionDateTime <= weekEnd)).Count();
            var upcomingExams = (await _uow.Exams.FindAsync(e => e.ExamDate >= now)).Count();
            var payments = (await _uow.Payments.FindAsync(p => p.DateTime >= monthStart))
                .Sum(p => p.Amount);

            return Ok(new DashboardStatsDto(students, groups, users, upcomingSessions, upcomingExams, payments));
        }
    }
}
