using Api.Security;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/exams")]
    public class ExamsController : ApiControllerBase
    {
        private readonly IExamService _exams;
        public ExamsController(IExamService exams) => _exams = exams;

        public record CreateExamRequest(int GroupId, string Name, int FullMark, int PassPercentage, DateTime ExamDate);

        [HttpGet]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetPaged([FromQuery] int? groupId, [FromQuery] int? year, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => FromResult(await _exams.GetPagedAsync(new ExamFilterRequest(groupId, year, page, pageSize)));

        [HttpGet("years")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetYears() => FromResult(await _exams.GetAvailableYearsAsync());

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _exams.GetByIdAsync(id));

        [HttpGet("{id:int}/ranking")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetRanking(int id) => FromResult(await _exams.GetRankingAsync(id));

        [HttpPost]
        [RequirePermission(Permissions.ManageExams)]
        public async Task<IActionResult> Create([FromBody] CreateExamRequest r)
        {
            var result = await _exams.CreateAsync(r.GroupId, r.Name, r.FullMark, r.PassPercentage, r.ExamDate);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageExams)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _exams.DeleteAsync(id));
    }

    [Route("api/exam-results")]
    public class ExamResultsController : ApiControllerBase
    {
        private readonly IExamResultService _results;
        private readonly INotificationService _notifications;

        public ExamResultsController(IExamResultService results, INotificationService notifications)
        {
            _results = results;
            _notifications = notifications;
        }

        public record CreateExamResultRequest(int ExamId, int StudentId, int StatusId, int ResultScore, bool ExceptFullMark);

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _results.GetByIdAsync(id));

        [HttpGet("by-exam/{examId:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetByExam(int examId) => FromResult(await _results.GetByExamAsync(examId));

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetByStudent(int studentId) => FromResult(await _results.GetByStudentAsync(studentId));

        [HttpGet("ranking/overall")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> OverallRanking([FromQuery] int? groupId, [FromQuery] int? examId, [FromQuery] int? year)
            => FromResult(await _results.GetOverallRankingAsync(groupId, examId, year));

        [HttpPost]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> Create([FromBody] CreateExamResultRequest r)
        {
            var result = await _results.CreateAsync(r.ExamId, r.StudentId, r.StatusId, r.ResultScore, r.ExceptFullMark);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPut("{id:int}")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExamResultRequest r)
            => FromResult(await _results.UpdateAsync(id, r.StatusId, r.ResultScore, r.ExceptFullMark));

        [HttpPost("{id:int}/publish-notify")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> PublishAndNotify(int id, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            await _notifications.SendExamResultPublishedAsync(id, sendEmail, sendWhatsApp);
            return Ok();
        }

        [HttpPost("notify-exam/{examId:int}")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> NotifyAllForExam(int examId, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            var count = await _notifications.SendExamResultsBulkAsync(examId, sendEmail, sendWhatsApp);
            return Ok(new { notified = count });
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _results.DeleteAsync(id));
    }
}
