using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class CenterDbContext : DbContext
    {
        public CenterDbContext(DbContextOptions<CenterDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
        public DbSet<NotificationSetting> NotificationSettings => Set<NotificationSetting>(); // NEW
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Grade> Grades => Set<Grade>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Deduction> Deductions => Set<Deduction>();
        public DbSet<CashTransaction> CashTransactions => Set<CashTransaction>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<DrawerSession> DrawerSessions => Set<DrawerSession>();
        public DbSet<SubjectGradeHandler> SubjectGradeHandlers => Set<SubjectGradeHandler>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<GroupSchedule> GroupSchedules => Set<GroupSchedule>();
        public DbSet<ClassSession> ClassSessions => Set<ClassSession>();
        public DbSet<StudentRegistration> StudentRegistrations => Set<StudentRegistration>();
        public DbSet<StudentGroupAggregation> StudentGroupAggregations => Set<StudentGroupAggregation>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<ExamResult> ExamResults => Set<ExamResult>();
        public DbSet<ExamStatus> ExamStatuses => Set<ExamStatus>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<MessageType> MessageTypes => Set<MessageType>();
        public DbSet<SessionStatus> SessionStatuses => Set<SessionStatus>();
        public DbSet<DigestSetting> DigestSettings => Set<DigestSetting>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().Navigation(s => s.Registrations).UsePropertyAccessMode(PropertyAccessMode.Field);
            modelBuilder.Entity<Group>().Ignore(g => g.SubjectGrade);
            modelBuilder.Entity<AttendanceRecord>(e =>
            {
                e.HasIndex("StudentId", "ClassSessionId").IsUnique();
            });
            foreach (var fk in modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.NoAction;
            }
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CenterDbContext).Assembly);
        }
    }
}
