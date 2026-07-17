using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Amount)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();
            builder.Property(p => p.Year)
                   .IsRequired();
            builder.Property(p => p.Month)
                   .IsRequired();
            builder.Property(p => p.Comment)
                   .HasMaxLength(500);
            builder.HasIndex(p => new { p.Year, p.Month });
            builder.HasOne(p => p.Student)
                   .WithMany()
                   .HasForeignKey("StudentId")
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Group)
                   .WithMany()
                   .HasForeignKey("GroupId")
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.PerformedBy)
                   .WithMany()
                   .HasForeignKey("PerformedByUserId")
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}