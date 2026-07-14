using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
    {
        public void Configure(EntityTypeBuilder<NotificationLog> builder)
        {
            builder.ToTable("NotificationLogs");

            builder.Property(l => l.EventType).IsRequired().HasMaxLength(100);
            builder.Property(l => l.Channel).IsRequired().HasMaxLength(20);
            builder.Property(l => l.Status).IsRequired().HasMaxLength(20);
            builder.Property(l => l.MessageBody).IsRequired();

            builder.HasOne(l => l.Student)
                   .WithMany()
                   .HasForeignKey(l => l.StudentId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(l => l.CreatedAt);
        }
    }
}
