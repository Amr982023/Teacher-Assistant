using Api.Security;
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

        public record CreatePaymentRequest(int StudentId, decimal Amount, int Month);

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _payments.GetByIdAsync(id));

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetByStudent(int studentId) => FromResult(await _payments.GetByStudentAsync(studentId));

        [HttpGet("unpaid/{month:int}")]
        [RequirePermission(Permissions.ViewPayments)]
        public async Task<IActionResult> GetUnpaid(int month) => FromResult(await _payments.GetUnpaidStudentsAsync(month));

        [HttpPost]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Create([FromBody] CreatePaymentRequest r)
        {
            var result = await _payments.CreateAsync(r.StudentId, CurrentUserId, r.Amount, r.Month);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPost("{id:int}/notify")]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Notify(int id, [FromQuery] bool sendEmail = true, [FromQuery] bool sendWhatsApp = true)
        {
            await _notifications.SendPaymentReceivedAsync(id, sendEmail, sendWhatsApp);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManagePayments)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _payments.DeleteAsync(id));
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
