using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
namespace Domain.Interfaces.UOW
{
    public interface IUnitOfWork : IDisposable
    {
        // ---------- Core ----------
        IUser Users { get; }
        IRole Roles { get; }
        IAttendanceRepository AttendanceRecords { get; }
        IPaymentSettingsRepository PaymentSettings { get; }
        IStudent Students { get; }
        IGrade Grades { get; }
        ISubjectRepository Subjects { get; }
        // ---------- Academic ----------
        ISubjectGradeHandlerRepository SubjectGradeHandlers { get; }
        IGroup Groups { get; }
        IGroupScheduleRepository GroupSchedules { get; }
        IClassSession ClassSessions { get; }
        // ---------- Student Operations ----------
        IStudentRegistration StudentRegistrations { get; }
        IStudentGroupAggregationRepository StudentGroupAggregations { get; }
        IPayment Payments { get; }
        // ---------- Exams ----------
        IExam Exams { get; }
        IExamResult ExamResults { get; }
        IExamStatusRepository ExamStatuses { get; }
        // ---------- Messaging ----------
        IMessage Messages { get; }
        IMessageTypeRepository MessageTypes { get; }
        // ---------- Session / Lookup ----------
        ISessionStatusRepository SessionStatuses { get; }
        // ---------- Deductions & Cash Drawer ----------
        IDeductionRepository Deductions { get; }
        ICashTransactionRepository CashTransactions { get; }
        IPaymentMethodRepository PaymentMethods { get; }
        IDrawerSessionRepository DrawerSessions { get; }
        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}