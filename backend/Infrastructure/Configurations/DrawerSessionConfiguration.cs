using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class DrawerSessionConfiguration : IEntityTypeConfiguration<DrawerSession>
    {
        public void Configure(EntityTypeBuilder<DrawerSession> builder)
        {
            builder.ToTable("DrawerSessions");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.OpenedAt).IsRequired();
            builder.Property(s => s.OpeningBalance).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(s => s.OpeningCash).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(10).IsRequired();
            builder.Property(s => s.ExpectedClosing).HasColumnType("decimal(18,2)");
            builder.Property(s => s.ExpectedCashClosing).HasColumnType("decimal(18,2)");
            builder.Property(s => s.CountedCash).HasColumnType("decimal(18,2)");
            builder.Property(s => s.Variance).HasColumnType("decimal(18,2)");
            builder.Property(s => s.Notes).HasMaxLength(500);
            builder.Property(s => s.CloseNotes).HasMaxLength(500);
            builder.Property(s => s.IsAutoOpened).IsRequired().HasDefaultValue(false);
            builder.HasOne(s => s.OpenedBy).WithMany().HasForeignKey(s => s.OpenedByUserId).IsRequired(false);
            builder.HasOne(s => s.ClosedBy).WithMany().HasForeignKey(s => s.ClosedByUserId).IsRequired(false);
            builder.HasIndex(s => s.Status);
            builder.HasIndex(s => s.OpenedAt);
        }
    }
}
