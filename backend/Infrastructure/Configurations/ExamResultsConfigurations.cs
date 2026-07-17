using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.ToTable("ExamResults");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Result).IsRequired();
            builder.Property(r => r.AttemptNumber).IsRequired().HasDefaultValue(1);

            builder.HasOne(r => r.Exam).WithMany().HasForeignKey("ExamId");
            builder.HasOne(r => r.Student).WithMany().HasForeignKey("StudentId");
            builder.HasOne(r => r.Status).WithMany().HasForeignKey("StatusId");

            // Multiple attempts allowed per (Exam, Student) — no unique constraint here.
            // Index for fast attempt/ranking lookups instead:
            builder.HasIndex("ExamId", "StudentId");
        }
    }
}