using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Configurations
{
    public class NotificationSettingConfiguration : IEntityTypeConfiguration<NotificationSetting>
    {
        public void Configure(EntityTypeBuilder<NotificationSetting> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Key).IsUnique();
            builder.Property(x => x.Key).HasMaxLength(100).IsRequired();
            builder.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();

            // Seed the same 5 automatic events that existed as hardcoded keys before.
            builder.HasData(
                new { Id = 1, Key = "payment_received", DisplayName = "Payment Received", Enabled = true },
                new { Id = 2, Key = "exam_result", DisplayName = "Exam Result Published", Enabled = true },
                new { Id = 3, Key = "enrollment_confirmation", DisplayName = "Enrollment Confirmed", Enabled = true },
                new { Id = 4, Key = "session_cancelled", DisplayName = "Session Cancelled", Enabled = true },
                new { Id = 5, Key = "attendance_marked", DisplayName = "Attendance Marked (auto)", Enabled = true }
            );
        }
    }
}
