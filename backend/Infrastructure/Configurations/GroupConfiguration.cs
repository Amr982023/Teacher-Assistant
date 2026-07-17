using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Domain.Models;
namespace Infrastructure.Configurations
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("Groups");
            builder.HasKey(g => g.Id);
            builder.HasIndex(g => g.SubjectGradeHandlerId)
                   .IsUnique();
            builder.Property(g => g.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(g => g.FirstSessionDate)
                   .IsRequired();
            builder.Property(g => g.IsActive)
                   .HasDefaultValue(true);
            builder.HasOne(g => g.SubjectGrade)
                   .WithMany()
                   .HasForeignKey(g => g.SubjectGradeHandlerId);
            builder.Navigation(g => g.Sessions)
                   .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}