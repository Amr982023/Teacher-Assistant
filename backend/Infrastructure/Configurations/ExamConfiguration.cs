using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.ToTable("Exams");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.Property(e => e.FullMark).IsRequired();
            builder.Property(e => e.PassPercentage).IsRequired().HasDefaultValue(50);
            builder.HasOne(e => e.Group).WithMany().HasForeignKey("GroupId");
        }
    }
}