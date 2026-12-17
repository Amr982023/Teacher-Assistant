using Api.Security;
using Application.DTOs;
using Application.Services;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/lookups")]
    public class LookupsController : ApiControllerBase
    {
        private readonly IGradeService _grades;
        private readonly ISubjectService _subjects;
        private readonly ISubjectGradeHandlerService _sgh;
        private readonly IMessageTypeService _messageTypes;
        private readonly ISessionStatusService _sessionStatuses;
        private readonly IExamStatusService _examStatuses;
        private readonly IPaymentSettingsService _paymentSettings;
        private readonly IPaymentMethodService _paymentMethods;

        public LookupsController(
            IGradeService grades, ISubjectService subjects, ISubjectGradeHandlerService sgh,
            IMessageTypeService messageTypes, ISessionStatusService sessionStatuses, IExamStatusService examStatuses,
            IPaymentSettingsService paymentSettings, IPaymentMethodService paymentMethods)
        {
            _grades = grades;
            _subjects = subjects;
            _sgh = sgh;
            _messageTypes = messageTypes;
            _sessionStatuses = sessionStatuses;
            _examStatuses = examStatuses;
            _paymentSettings = paymentSettings;
            _paymentMethods = paymentMethods;
        }

        public record NameRequest(string Name);

        // ---------- Grades ----------
        [HttpGet("grades")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetGrades() => FromResult(await _grades.GetAllAsync());

        [HttpPost("grades")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateGrade([FromBody] NameRequest r) => FromResult(await _grades.CreateAsync(r.Name));

        [HttpDelete("grades/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteGrade(int id) => FromResult(await _grades.DeleteAsync(id));

        // ---------- Subjects ----------
        [HttpGet("subjects")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetSubjects() => FromResult(await _subjects.GetAllAsync());

        [HttpPost("subjects")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateSubject([FromBody] NameRequest r) => FromResult(await _subjects.CreateAsync(r.Name));

        [HttpDelete("subjects/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteSubject(int id) => FromResult(await _subjects.DeleteAsync(id));

        // ---------- Subject/Grade fee handlers ----------
        public record SghRequest(int SubjectId, int GradeId, decimal Fees);

        [HttpGet("subject-grade-handlers")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetSgh() => FromResult(await _sgh.GetAllAsync());

        [HttpPost("subject-grade-handlers")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateSgh([FromBody] SghRequest r)
            => FromResult(await _sgh.CreateAsync(r.SubjectId, r.GradeId, r.Fees));

        [HttpDelete("subject-grade-handlers/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteSgh(int id) => FromResult(await _sgh.DeleteAsync(id));

        // ---------- Message types ----------
        [HttpGet("message-types")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetMessageTypes() => FromResult(await _messageTypes.GetAllAsync());

        [HttpPost("message-types")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateMessageType([FromBody] NameRequest r) => FromResult(await _messageTypes.CreateAsync(r.Name));

        [HttpDelete("message-types/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteMessageType(int id) => FromResult(await _messageTypes.DeleteAsync(id));

        // ---------- Session statuses ----------
        [HttpGet("session-statuses")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetSessionStatuses() => FromResult(await _sessionStatuses.GetAllAsync());

        [HttpPost("session-statuses")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateSessionStatus([FromBody] NameRequest r) => FromResult(await _sessionStatuses.CreateAsync(r.Name));

        [HttpDelete("session-statuses/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteSessionStatus(int id) => FromResult(await _sessionStatuses.DeleteAsync(id));

        // ---------- Exam statuses ----------
        [HttpGet("exam-statuses")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetExamStatuses() => FromResult(await _examStatuses.GetAllAsync());

        [HttpPost("exam-statuses")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreateExamStatus([FromBody] NameRequest r) => FromResult(await _examStatuses.CreateAsync(r.Name));

        [HttpDelete("exam-statuses/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> DeleteExamStatus(int id) => FromResult(await _examStatuses.DeleteAsync(id));

        // ---------- Payment settings (due days for outstanding alerts) ----------
        public record DueDaysRequest(int DueDays);

        [HttpGet("payment-settings")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetPaymentSettings() => FromResult(await _paymentSettings.GetAsync());

        // ---------- Payment methods (the drawer reconciles per method) ----------
        [HttpGet("payment-methods")]
        [RequirePermission(Permissions.ViewLookups)]
        public async Task<IActionResult> GetPaymentMethods([FromQuery] bool onlyActive = false)
            => FromResult(await _paymentMethods.GetAllAsync(onlyActive));

        [HttpPost("payment-methods")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> CreatePaymentMethod([FromBody] CreatePaymentMethodRequest r)
            => FromResult(await _paymentMethods.CreateAsync(r));

        [HttpPut("payment-methods/{id:int}")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> UpdatePaymentMethod(int id, [FromBody] UpdatePaymentMethodRequest r)
            => FromResult(await _paymentMethods.UpdateAsync(id, r));

        [HttpPut("payment-settings")]
        [RequirePermission(Permissions.ManageLookups)]
        public async Task<IActionResult> UpdatePaymentSettings([FromBody] DueDaysRequest r) => FromResult(await _paymentSettings.UpdateAsync(r.DueDays));
    }
}