using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _uow;
        private readonly IServiceScopeFactory _scopeFactory; // used for the fire-and-forget email

        public AttendanceService(IUnitOfWork uow, IServiceScopeFactory scopeFactory)
        {
            _uow = uow;
            _scopeFactory = scopeFactory;
        }

        public async Task<Result<SessionAttendanceDto>> GetForSessionAsync(int sessionId)
        {
            var session = await _uow.ClassSessions.GetWithGroupAsync(sessionId);
            if (session is null)
                return Result<SessionAttendanceDto>.Failure("Class session not found.");

            await EnsureRecordsExistAsync(session);

            var records = (await _uow.AttendanceRecords.GetBySessionAsync(sessionId))
                .Select(ToDto)
                .ToList();

            return Result<SessionAttendanceDto>.Success(new SessionAttendanceDto(
                session.Id,
                session.Group.Name,
                session.SessionNumber,
                session.SessionDateTime,
                records.Count(r => r.Status == "Present"),
                records.Count(r => r.Status == "Absent"),
                records));
        }

        public async Task<Result<AttendanceDto>> MarkPresentAsync(int sessionId, int studentId)
        {
            var record = await GetOrCreateRecordAsync(sessionId, studentId);
            if (!record.IsSuccess) return Result<AttendanceDto>.Failure(record.ErrorMessage!);

            record.Value!.MarkPresent();
            await _uow.AttendanceRecords.UpdateAsync(record.Value);
            await _uow.SaveChangesAsync();

            FireAndForgetSingleNotification(record.Value.Id);

            return Result<AttendanceDto>.Success(ToDto(record.Value));
        }

        public async Task<Result<AttendanceDto>> MarkAbsentAsync(int sessionId, int studentId)
        {
            var record = await GetOrCreateRecordAsync(sessionId, studentId);
            if (!record.IsSuccess) return Result<AttendanceDto>.Failure(record.ErrorMessage!);

            record.Value!.MarkAbsent();
            await _uow.AttendanceRecords.UpdateAsync(record.Value);
            await _uow.SaveChangesAsync();

            return Result<AttendanceDto>.Success(ToDto(record.Value));
        }

        public async Task<Result<NotifyResultDto>> NotifyAbsentAsync(int sessionId, bool sendEmail, bool sendWhatsApp)
        {
            if (!sendEmail && !sendWhatsApp)
                return Result<NotifyResultDto>.Failure("Select at least one channel (email or WhatsApp).");

            var session = await _uow.ClassSessions.GetWithGroupAsync(sessionId);
            if (session is null)
                return Result<NotifyResultDto>.Failure("Class session not found.");

            var absent = (await _uow.AttendanceRecords.GetBySessionAsync(sessionId))
                .Where(a => a.Status == AttendanceStatus.Absent)
                .ToList();

            using var scope = _scopeFactory.CreateScope();
            var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var result = await notifications.SendAbsenceNotifyAsync(session, absent, sendEmail, sendWhatsApp);

            return Result<NotifyResultDto>.Success(result);
        }

        public async Task<Result<NotifyResultDto>> NotifyPresentAsync(int sessionId, bool sendEmail, bool sendWhatsApp)
        {
            if (!sendEmail && !sendWhatsApp)
                return Result<NotifyResultDto>.Failure("Select at least one channel (email or WhatsApp).");

            var session = await _uow.ClassSessions.GetWithGroupAsync(sessionId);
            if (session is null)
                return Result<NotifyResultDto>.Failure("Class session not found.");

            var present = (await _uow.AttendanceRecords.GetBySessionAsync(sessionId))
                .Where(a => a.Status == AttendanceStatus.Present)
                .ToList();

            using var scope = _scopeFactory.CreateScope();
            var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var result = await notifications.SendAttendanceNotifyAllAsync(session, present, sendEmail, sendWhatsApp);

            return Result<NotifyResultDto>.Success(result);
        }

        // ------------------------------------------------------------

        private void FireAndForgetSingleNotification(int attendanceRecordId)
        {
            _ = Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
                try { await notifications.SendAttendanceMarkedAsync(attendanceRecordId); }
                catch { /* failures are already logged + written to NotificationLogs inside the service */ }
            });
        }

        private async Task EnsureRecordsExistAsync(ClassSession session)
        {
            var enrolled = await _uow.StudentGroupAggregations.FindAsync(a => a.GroupId == session.Group.Id);

            foreach (var link in enrolled)
            {
                var exists = await _uow.AttendanceRecords.GetByStudentAndSessionAsync(link.StudentId, session.Id);
                if (exists is not null) continue;

                var student = await _uow.Students.GetByIdAsync(link.StudentId);
                if (student is null) continue;

                var created = AttendanceRecord.Create(student, session);
                if (!created.IsSuccess) continue;

                // TrySaveNewAsync saves immediately and returns false (without throwing)
                // if a concurrent request already created this record — that's fine,
                // the records list read right after this loop will pick up the winner's row.
                await _uow.AttendanceRecords.TrySaveNewAsync(created.Value!);
            }
        }

        private async Task<Result<AttendanceRecord>> GetOrCreateRecordAsync(int sessionId, int studentId)
        {
            var existing = await _uow.AttendanceRecords.GetByStudentAndSessionAsync(studentId, sessionId);
            if (existing is not null) return Result<AttendanceRecord>.Success(existing);

            var session = await _uow.ClassSessions.GetWithGroupAsync(sessionId);
            if (session is null) return Result<AttendanceRecord>.Failure("Class session not found.");

            var student = await _uow.Students.GetByIdAsync(studentId);
            if (student is null) return Result<AttendanceRecord>.Failure("Student not found.");

            var created = AttendanceRecord.Create(student, session);
            if (!created.IsSuccess) return Result<AttendanceRecord>.Failure(created.ErrorMessage!);

            var saved = await _uow.AttendanceRecords.TrySaveNewAsync(created.Value!);
            if (saved)
                return Result<AttendanceRecord>.Success(created.Value!);

            // Lost the race — someone else inserted it first. Fetch the winning row.
            var winner = await _uow.AttendanceRecords.GetByStudentAndSessionAsync(studentId, sessionId);
            if (winner is null)
                return Result<AttendanceRecord>.Failure("Could not resolve attendance record after conflict.");

            return Result<AttendanceRecord>.Success(winner);
        }

        private static AttendanceDto ToDto(AttendanceRecord a) => new(
            a.Id, a.Student.Id, a.Student.FullName, a.Status.ToString(),
            a.MarkedAt, a.NotificationSent, a.NotificationSentAt);
    }
}