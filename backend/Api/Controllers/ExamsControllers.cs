using Api.Security;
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

        public record CreateExamRequest(int GroupId, string Name, int FullMark, DateTime ExamDate);

        [HttpGet]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetAll([FromQuery] int? groupId)
            => FromResult(groupId.HasValue ? await _exams.GetByGroupAsync(groupId.Value) : await _exams.GetAllAsync());

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _exams.GetByIdAsync(id));

        [HttpPost]
        [RequirePermission(Permissions.ManageExams)]
        public async Task<IActionResult> Create([FromBody] CreateExamRequest r)
        {
            var result = await _exams.CreateAsync(r.GroupId, r.Name, r.FullMark, r.ExamDate);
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

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewExams)]
        public async Task<IActionResult> GetByStudent(int studentId) => FromResult(await _results.GetByStudentAsync(studentId));

        [HttpPost]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> Create([FromBody] CreateExamResultRequest r)
        {
            var result = await _results.CreateAsync(r.ExamId, r.StudentId, r.StatusId, r.ResultScore, r.ExceptFullMark);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPost("{id:int}/publish-notify")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> PublishAndNotify(int id, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            await _notifications.SendExamResultPublishedAsync(id, sendEmail, sendWhatsApp);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageExamResults)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _results.DeleteAsync(id));
    }
}
