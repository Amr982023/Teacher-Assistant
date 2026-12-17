using Api.Security;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/payments")]
    public class PaymentsController : ApiControllerBase
    {
        private readonly IPaymentService _payments;
        private readonly INotificationService _notifications;

        public PaymentsController(IPaymentService payments, INotificationService notifications)
        {
            _payments = payments;
            _notifications = notifications;
        }

        public record CreatePaymentRequest(int StudentId, int GroupId, decimal Amount, int Year, int Month, string? Comment, int? PaymentMethodId);

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _payments.GetByIdAsync(id));

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetByStudent(int studentId) => FromResult(await _payments.GetByStudentAsync(studentId));

        [HttpGet]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetAll() => FromResult(await _payments.GetAllAsync());

        [HttpGet("due")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetDue([FromQuery] int studentId, [FromQuery] int groupId, [FromQuery] int year, [FromQuery] int month)
            => FromResult(await _payments.GetDueInfoAsync(studentId, groupId, year, month));

        [HttpGet("outstanding")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetOutstanding(
            [FromQuery] int? year, [FromQuery] int? month, [FromQuery] int? groupId, [FromQuery] bool onlyActiveGroups = true)
            => FromResult(await _payments.GetOutstandingAsync(year, month, groupId, onlyActiveGroups));

        [HttpPost]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Create([FromBody] CreatePaymentRequest r)
        {
            var result = await _payments.CreateAsync(
                r.StudentId, r.GroupId, CurrentUserId, r.Amount, r.Year, r.Month, r.Comment, r.PaymentMethodId);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        /// <summary>Collects the rest of a month against the payment row that already exists.</summary>
        [HttpPost("{id:int}/settle")]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Settle(int id, [FromBody] SettlePaymentRequest r)
            => FromResult(await _payments.SettleAsync(id, r.Amount, r.PaymentMethodId, CurrentUserId, r.Comment));

        [HttpPost("{id:int}/notify")]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Notify(int id, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            await _notifications.SendPaymentReceivedAsync(id, sendEmail, sendWhatsApp);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _payments.DeleteAsync(id, CurrentUserId));
    }

    [Route("api/student-registrations")]
    public class StudentRegistrationsController : ApiControllerBase
    {
        private readonly IStudentRegistrationService _regs;
        public StudentRegistrationsController(IStudentRegistrationService regs) => _regs = regs;

        public record RegisterRequest(int StudentId, int SessionId);

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewStudents)]
        public async Task<IActionResult> GetByStudent(int studentId) => FromResult(await _regs.GetByStudentAsync(studentId));

        [HttpPost]
        [RequirePermission(Permissions.ManageSessions)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest r) => FromResult(await _regs.RegisterAsync(r.StudentId, r.SessionId));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageSessions)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _regs.DeleteAsync(id));
    }

    [Route("api/messages")]
    public class MessagesController : ApiControllerBase
    {
        private readonly IMessageService _messages;
        public MessagesController(IMessageService messages) => _messages = messages;

        public record CreateMessageRequest(int MessageTypeId, string Text);

        [HttpGet]
        [RequirePermission(Permissions.ViewNotifications)]
        public async Task<IActionResult> GetAll([FromQuery] int? typeId)
            => FromResult(typeId.HasValue ? await _messages.GetByTypeAsync(typeId.Value) : await _messages.GetAllAsync());

        [HttpPost]
        [RequirePermission(Permissions.SendNotifications)]
        public async Task<IActionResult> Create([FromBody] CreateMessageRequest r) => FromResult(await _messages.CreateAsync(r.MessageTypeId, r.Text));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.SendNotifications)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _messages.DeleteAsync(id));
    }
}