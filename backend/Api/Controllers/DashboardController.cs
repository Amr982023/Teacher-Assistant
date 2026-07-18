using System;
using System.Linq;
using System.Threading.Tasks;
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
        private readonly Application.ServicesInterfaces.ICashDrawerService _cashDrawer;

        public DashboardController(IUnitOfWork uow, Application.ServicesInterfaces.ICashDrawerService cashDrawer)
        {
            _uow = uow;
            _cashDrawer = cashDrawer;
        }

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

        // ?? Students tab ?????????????????????????????????????????????????????
        public record StudentsStatsDto(
            int TotalStudents, int MaleCount, int FemaleCount,
            decimal MalePercent, decimal FemalePercent,
            int StudentsWithoutEmail, decimal WithoutEmailPercent);

        [HttpGet("students")]
        [RequirePermission(Permissions.ViewDashboard)]
        public async Task<IActionResult> GetStudentsStats()
        {
            var students = (await _uow.Students.GetAllAsync()).ToList();
            var total = students.Count;

            var male = students.Count(s => s.Gender == "Male");
            var female = students.Count(s => s.Gender == "Female");
            var withoutEmail = students.Count(s => string.IsNullOrWhiteSpace(s.Email));

            decimal Pct(int part) => total == 0 ? 0 : Math.Round((decimal)part / total * 100, 1);

            return Ok(new StudentsStatsDto(
                total, male, female, Pct(male), Pct(female),
                withoutEmail, Pct(withoutEmail)));
        }

        // ?? Groups tab ???????????????????????????????????????????????????????
        public record GroupsStatsDto(
            int TotalGroups, int ActiveGroups, int InactiveGroups,
            decimal ActivePercent, decimal AvgStudentsPerGroup);

        [HttpGet("groups")]
        [RequirePermission(Permissions.ViewDashboard)]
        public async Task<IActionResult> GetGroupsStats()
        {
            var groups = (await _uow.Groups.GetAllAsync()).ToList();
            var total = groups.Count;
            var active = groups.Count(g => g.IsActive);
            var inactive = total - active;

            // StudentGroupAggregations = one row per enrollment, so count / group count = avg size.
            var enrollments = (await _uow.StudentGroupAggregations.GetAllAsync()).Count();
            var avgSize = total == 0 ? 0 : Math.Round((decimal)enrollments / total, 1);

            var activePercent = total == 0 ? 0 : Math.Round((decimal)active / total * 100, 1);

            return Ok(new GroupsStatsDto(total, active, inactive, activePercent, avgSize));
        }

        // ?? Sessions tab ?????????????????????????????????????????????????????
        public record SessionsStatsDto(
            int SessionsToday, int SessionsThisWeek, int SessionsThisMonth, int SessionsPast30Days);

        [HttpGet("sessions")]
        [RequirePermission(Permissions.ViewDashboard)]
        public async Task<IActionResult> GetSessionsStats()
        {
            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var todayEnd = todayStart.AddDays(1);
            var weekEnd = now.AddDays(7);
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1);
            var past30 = now.AddDays(-30);

            var today = (await _uow.ClassSessions.FindAsync(
                s => s.SessionDateTime >= todayStart && s.SessionDateTime < todayEnd)).Count();
            var thisWeek = (await _uow.ClassSessions.FindAsync(
                s => s.SessionDateTime >= now && s.SessionDateTime <= weekEnd)).Count();
            var thisMonth = (await _uow.ClassSessions.FindAsync(
                s => s.SessionDateTime >= monthStart && s.SessionDateTime < monthEnd)).Count();
            var past30Days = (await _uow.ClassSessions.FindAsync(
                s => s.SessionDateTime >= past30 && s.SessionDateTime <= now)).Count();

            return Ok(new SessionsStatsDto(today, thisWeek, thisMonth, past30Days));
        }

        // ?? Payments tab ?????????????????????????????????????????????????????
        public record PaymentsStatsDto(
            decimal PaymentsThisMonth, decimal PaymentsThisWeek,
            decimal DeductionsThisMonth, decimal NetCashThisMonth,
            decimal CurrentCashBalance);

        [HttpGet("payments")]
        [RequirePermission(Permissions.ViewDashboard)]
        public async Task<IActionResult> GetPaymentsStats()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var weekStart = now.AddDays(-7);

            var paymentsThisMonth = (await _uow.Payments.FindAsync(p => p.DateTime >= monthStart)).Sum(p => p.Amount);
            var paymentsThisWeek = (await _uow.Payments.FindAsync(p => p.DateTime >= weekStart)).Sum(p => p.Amount);
            var deductionsThisMonth = (await _uow.Deductions.FindAsync(d => d.DateTime >= monthStart)).Sum(d => d.Amount);

            var summary = await _cashDrawer.GetSummaryAsync(null, null);
            var currentBalance = summary.IsSuccess ? summary.Value!.CurrentBalance : 0m;

            return Ok(new PaymentsStatsDto(
                paymentsThisMonth, paymentsThisWeek, deductionsThisMonth,
                paymentsThisMonth - deductionsThisMonth, currentBalance));
        }
    }
}