using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Application.ServicesInterfaces.Email;
using Application.Settings;
using Domain.Interfaces.UOW;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _uow;
        private readonly CenterDbContext _db;
        private readonly IEmailService _email;
        private readonly IWhatsAppService _whatsApp;
        private readonly CenterSettings _center;
        private readonly IConfiguration _config;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IUnitOfWork uow, CenterDbContext db, IEmailService email, IWhatsAppService whatsApp,
            CenterSettings center, IConfiguration config, ILogger<NotificationService> logger)
        {
            _uow = uow;
            _db = db;
            _email = email;
            _whatsApp = whatsApp;
            _center = center;
            _config = config;
            _logger = logger;
        }

        // ===================================================================
        // Templates
        // ===================================================================

        private string AttendanceMarkedMessage(Student s, ClassSession session, DateTime markedAt) =>
            $"Hi,\n\n{s.FullName} attended \"{session.Group.Name}\" (session #{session.SessionNumber}) " +
            $"on {session.SessionDateTime:dd MMM yyyy HH:mm}.\nCheck-in time: {markedAt:dd MMM yyyy HH:mm}.\n\n— {_center.CenterName}";

        private string AbsenceMessage(Student s, ClassSession session) =>
            $"Hi,\n\n{s.FullName} was marked absent from \"{session.Group.Name}\" (session #{session.SessionNumber}) " +
            $"on {session.SessionDateTime:dd MMM yyyy HH:mm}.\n\n— {_center.CenterName}";

        private string PaymentReceivedMessage(Student s, Payment p) =>
            $"Hi {s.FullName},\n\nWe've received your payment of {p.Amount:C} at {_center.CenterName}. Thank you!\n\n— {_center.CenterName}";

        private string ExamResultMessage(Student s, Exam exam, ExamResult r) =>
            r.Result >= exam.FullMark * 0.5m
                ? $"Congratulations {s.FullName}!\n\nYour result for \"{exam.Name}\" is {r.Result}/{exam.FullMark}. Well done!\n\n— {_center.CenterName}"
                : $"Hi {s.FullName},\n\nYour result for \"{exam.Name}\" was {r.Result}/{exam.FullMark}. Don't worry — we'll help you catch up.\n\n— {_center.CenterName}";

        private string EnrollmentConfirmedMessage(Student s, Group g) =>
            $"Hi {s.FullName},\n\nYou've been enrolled in group \"{g.Name}\" at {_center.CenterName}. See you in class!\n\n— {_center.CenterName}";

        private string SessionCancelledMessage(Group g, DateTime date) =>
            $"Dear parent/student,\n\nThe session for group \"{g.Name}\" scheduled on {date:dd MMM yyyy HH:mm} has been cancelled. We'll notify you of the make-up date.\n\n— {_center.CenterName}";

        // ===================================================================
        // Attendance
        // ===================================================================

        // Single, automatic — fired in the background (email only) when a student is marked present
        public async Task SendAttendanceMarkedAsync(int attendanceRecordId)
        {
            if (!IsEnabled("attendance_marked")) return;

            var record = await _db.AttendanceRecords
                .Include(a => a.Student)
                .Include(a => a.ClassSession).ThenInclude(s => s.Group)
                .FirstOrDefaultAsync(a => a.Id == attendanceRecordId);

            if (record?.Student is null || record.MarkedAt is null) return;
            if (string.IsNullOrWhiteSpace(record.Student.Email)) return; // no email on file — nothing to send

            var message = AttendanceMarkedMessage(record.Student, record.ClassSession, record.MarkedAt.Value);
            var status = "SENT";
            try
            {
                await _email.SendMessageAsync(record.Student.Email, message);
                record.MarkNotificationSent();
                _db.AttendanceRecords.Update(record);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Notification] Attendance email failed → student {Id}", record.Student.Id);
                status = "FAILED";
            }

            await WriteLogAsync(record.Student.Id, "attendance_marked", "EMAIL", status, message);
        }

        // Bulk — "notify absent parents" — email and/or WhatsApp, driven by the caller's flags
        public async Task<NotifyResultDto> SendAbsenceNotifyAsync(
            ClassSession session, IEnumerable<AttendanceRecord> absentRecords, bool sendEmail, bool sendWhatsApp)
        {
            int sent = 0, skipped = 0, failed = 0;

            foreach (var record in absentRecords)
            {
                var student = record.Student;
                var message = AbsenceMessage(student, session);

                if (sendEmail)
                {
                    if (string.IsNullOrWhiteSpace(student.Email))
                    {
                        skipped++;
                        await WriteLogAsync(student.Id, "absence_notify", "EMAIL", "SKIPPED", message);
                    }
                    else
                    {
                        try
                        {
                            await _email.SendMessageAsync(student.Email, message);
                            sent++;
                            await WriteLogAsync(student.Id, "absence_notify", "EMAIL", "SENT", message);
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "[Notification] Absence email failed → student {Id}", student.Id);
                            await WriteLogAsync(student.Id, "absence_notify", "EMAIL", "FAILED", message);
                        }
                    }
                }

                if (sendWhatsApp)
                {
                    var phone = student.GuardianPhone ?? student.PersonalPhone;
                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        skipped++;
                        await WriteLogAsync(student.Id, "absence_notify", "WHATSAPP", "SKIPPED", message);
                    }
                    else
                    {
                        try
                        {
                            await _whatsApp.SendAsync(phone, message);
                            sent++;
                            await WriteLogAsync(student.Id, "absence_notify", "WHATSAPP", "SENT", message);
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "[Notification] Absence WhatsApp failed → student {Id}", student.Id);
                            await WriteLogAsync(student.Id, "absence_notify", "WHATSAPP", "FAILED", message);
                        }
                    }
                }
            }

            return new NotifyResultDto(sent, skipped, failed);
        }

        // Bulk — "notify present parents" — email and/or WhatsApp, driven by the caller's flags
        public async Task<NotifyResultDto> SendAttendanceNotifyAllAsync(
            ClassSession session, IEnumerable<AttendanceRecord> presentRecords, bool sendEmail, bool sendWhatsApp)
        {
            int sent = 0, skipped = 0, failed = 0;
            var touched = new List<AttendanceRecord>();

            foreach (var record in presentRecords)
            {
                var student = record.Student;
                if (record.MarkedAt is null)
                {
                    skipped++;
                    continue;
                }

                var message = AttendanceMarkedMessage(student, session, record.MarkedAt.Value);
                var recordTouched = false;

                if (sendEmail)
                {
                    if (string.IsNullOrWhiteSpace(student.Email))
                    {
                        skipped++;
                        await WriteLogAsync(student.Id, "attendance_notify_all", "EMAIL", "SKIPPED", message);
                    }
                    else
                    {
                        try
                        {
                            await _email.SendMessageAsync(student.Email, message);
                            sent++;
                            recordTouched = true;
                            await WriteLogAsync(student.Id, "attendance_notify_all", "EMAIL", "SENT", message);
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "[Notification] Attendance email failed → student {Id}", student.Id);
                            await WriteLogAsync(student.Id, "attendance_notify_all", "EMAIL", "FAILED", message);
                        }
                    }
                }

                if (sendWhatsApp)
                {
                    var phone = student.GuardianPhone ?? student.PersonalPhone;
                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        skipped++;
                        await WriteLogAsync(student.Id, "attendance_notify_all", "WHATSAPP", "SKIPPED", message);
                    }
                    else
                    {
                        try
                        {
                            await _whatsApp.SendAsync(phone, message);
                            sent++;
                            recordTouched = true;
                            await WriteLogAsync(student.Id, "attendance_notify_all", "WHATSAPP", "SENT", message);
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "[Notification] Attendance WhatsApp failed → student {Id}", student.Id);
                            await WriteLogAsync(student.Id, "attendance_notify_all", "WHATSAPP", "FAILED", message);
                        }
                    }
                }

                if (recordTouched)
                {
                    record.MarkNotificationSent();
                    touched.Add(record);
                }
            }

            if (touched.Count > 0)
            {
                _db.AttendanceRecords.UpdateRange(touched);
                await _db.SaveChangesAsync();
            }

            return new NotifyResultDto(sent, skipped, failed);
        }

        // ===================================================================
        // Event-triggered sends
        // ===================================================================

        public async Task SendPaymentReceivedAsync(int paymentId, bool sendEmail = true, bool sendWhatsApp = true)
        {
            if (!IsEnabled("payment_received")) return;

            var payment = await _db.Payments.Include(p => p.Student).FirstOrDefaultAsync(p => p.Id == paymentId);
            if (payment?.Student is null) return;

            await DeliverAsync(payment.Student, PaymentReceivedMessage(payment.Student, payment), "payment_received", sendEmail, sendWhatsApp);
        }

        public async Task SendExamResultPublishedAsync(int examResultId, bool sendEmail = true, bool sendWhatsApp = true)
        {
            if (!IsEnabled("exam_result")) return;

            var result = await _db.ExamResults
                .Include(r => r.Student)
                .Include(r => r.Exam)
                .FirstOrDefaultAsync(r => r.Id == examResultId);
            if (result?.Student is null || result.Exam is null) return;

            await DeliverAsync(result.Student, ExamResultMessage(result.Student, result.Exam, result), "exam_result", sendEmail, sendWhatsApp);
        }

        public async Task SendEnrollmentConfirmedAsync(int studentId, int groupId, bool sendEmail = true, bool sendWhatsApp = true)
        {
            if (!IsEnabled("enrollment_confirmation")) return;

            var student = await _uow.Students.GetByIdAsync(studentId);
            var group = await _uow.Groups.GetByIdAsync(groupId);
            if (student is null || group is null) return;

            await DeliverAsync(student, EnrollmentConfirmedMessage(student, group), "enrollment_confirmation", sendEmail, sendWhatsApp);
        }

        public async Task SendSessionCancelledAsync(int sessionId, bool sendEmail = true, bool sendWhatsApp = true)
        {
            if (!IsEnabled("session_cancelled")) return;

            var session = await _db.ClassSessions.Include(s => s.Group).FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session?.Group is null) return;

            var enrolled = await _uow.StudentGroupAggregations.FindAsync(a => a.GroupId == session.Group.Id);
            foreach (var link in enrolled)
            {
                var student = await _uow.Students.GetByIdAsync(link.StudentId);
                if (student is null) continue;
                await DeliverAsync(student, SessionCancelledMessage(session.Group, session.SessionDateTime),
                    "session_cancelled", sendEmail, sendWhatsApp);
            }
        }

        public async Task SendCustomAsync(SendCustomNotificationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                _logger.LogWarning("[Notification] SendCustomAsync called with empty message.");
                return;
            }

            IEnumerable<Student> students = request.SendTo?.ToLowerInvariant() switch
            {
                "group" when request.GroupId.HasValue =>
                    await ResolveGroupStudentsAsync(request.GroupId.Value),

                "specific" when request.StudentIds is { Count: > 0 } =>
                    await ResolveSpecificStudentsAsync(request.StudentIds),

                _ => await _uow.Students.GetAllAsync()
            };

            foreach (var student in students)
                await DeliverAsync(student, request.Message, "custom", request.SendEmail, request.SendWhatsApp);
        }

        private async Task<IEnumerable<Student>> ResolveGroupStudentsAsync(int groupId)
        {
            var links = await _uow.StudentGroupAggregations.FindAsync(a => a.GroupId == groupId);
            var result = new List<Student>();
            foreach (var l in links)
            {
                var s = await _uow.Students.GetByIdAsync(l.StudentId);
                if (s is not null) result.Add(s);
            }
            return result;
        }

        private async Task<IEnumerable<Student>> ResolveSpecificStudentsAsync(List<int> ids)
        {
            var result = new List<Student>();
            foreach (var id in ids)
            {
                var s = await _uow.Students.GetByIdAsync(id);
                if (s is not null) result.Add(s);
            }
            return result;
        }

        // ===================================================================
        // Delivery — e-mail first, then WhatsApp
        // ===================================================================

        private async Task DeliverAsync(Student student, string message, string eventType, bool sendEmail, bool sendWhatsApp)
        {
            if (sendEmail)
            {
                if (string.IsNullOrWhiteSpace(student.Email))
                {
                    await WriteLogAsync(student.Id, eventType, "EMAIL", "SKIPPED", message);
                }
                else
                {
                    var status = "SENT";
                    try { await _email.SendMessageAsync(student.Email, message); }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[Notification] Email failed → student {Id}", student.Id);
                        status = "FAILED";
                    }
                    await WriteLogAsync(student.Id, eventType, "EMAIL", status, message);
                }
            }

            if (sendWhatsApp)
            {
                var phone = student.GuardianPhone ?? student.PersonalPhone;
                if (string.IsNullOrWhiteSpace(phone))
                {
                    await WriteLogAsync(student.Id, eventType, "WHATSAPP", "SKIPPED", message);
                }
                else
                {
                    var status = "SENT";
                    try { await _whatsApp.SendAsync(phone, message); }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[Notification] WhatsApp failed → student {Id}", student.Id);
                        status = "FAILED";
                    }
                    await WriteLogAsync(student.Id, eventType, "WHATSAPP", status, message);
                }
            }
        }

        private async Task WriteLogAsync(int studentId, string eventType, string channel, string status, string message)
        {
            _db.NotificationLogs.Add(NotificationLog.Create(studentId, eventType, channel, status, message));
            await _db.SaveChangesAsync();
        }

        // ===================================================================
        // Settings / Logs
        // ===================================================================

        public Task<IEnumerable<NotificationSettingDto>> GetSettingsAsync()
        {
            var keys = new[]
            {
                ("payment_received", "Payment Received"),
                ("exam_result", "Exam Result Published"),
                ("enrollment_confirmation", "Enrollment Confirmed"),
                ("session_cancelled", "Session Cancelled"),
                ("attendance_marked", "Attendance Marked (auto)"),
            };

            return Task.FromResult(keys.Select(k => new NotificationSettingDto(k.Item1, k.Item2, IsEnabled(k.Item1))));
        }

        public Task UpdateSettingAsync(string key, bool enabled) => Task.CompletedTask;

        public async Task<IEnumerable<NotificationLogDto>> GetLogsAsync(int take = 100)
        {
            return await _db.NotificationLogs
                .Include(l => l.Student)
                .OrderByDescending(l => l.CreatedAt)
                .Take(take)
                .Select(l => new NotificationLogDto(
                    l.Id, l.StudentId, l.Student != null ? l.Student.FullName : null,
                    l.EventType, l.Channel, l.Status, l.CreatedAt))
                .ToListAsync();
        }
        public async Task<int> SendExamResultsBulkAsync(int examId, bool sendEmail, bool sendWhatsApp)
        {
            var resultIds = await _db.ExamResults
                .Where(r => EF.Property<int>(r, "ExamId") == examId)
                .Select(r => r.Id)
                .ToListAsync();

            foreach (var id in resultIds)
                await SendExamResultPublishedAsync(id, sendEmail, sendWhatsApp);

            return resultIds.Count;
        }
        private bool IsEnabled(string key)
        {
            var raw = _config[$"NotificationSettings:{key}"];
            return raw is null || (bool.TryParse(raw, out var val) && val);
        }
    }
}