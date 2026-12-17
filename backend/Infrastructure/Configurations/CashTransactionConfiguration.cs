using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class CashTransactionConfiguration : IEntityTypeConfiguration<CashTransaction>
    {
        public void Configure(EntityTypeBuilder<CashTransaction> builder)
        {
            builder.ToTable("CashTransactions");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.DateTime).IsRequired();
            builder.Property(t => t.BusinessDate).HasColumnType("date").IsRequired();
            builder.Property(t => t.Direction).HasConversion<string>().HasMaxLength(10).IsRequired();
            builder.Property(t => t.Source).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(t => t.Kind).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(t => t.BalanceAfter).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(t => t.Note).HasMaxLength(500);
            builder.Property(t => t.ReferenceId);
            builder.HasOne(t => t.PaymentMethod).WithMany().HasForeignKey(t => t.PaymentMethodId).IsRequired(false);
            builder.HasOne(t => t.DrawerSession).WithMany().HasForeignKey(t => t.DrawerSessionId).IsRequired(false);
            builder.Property(t => t.RecordedByUserId);
            builder.HasIndex(t => t.DateTime);
            builder.HasIndex(t => t.BusinessDate);
            builder.HasIndex(t => t.Id);
            builder.HasIndex(t => t.DrawerSessionId);
            builder.HasIndex(t => t.PaymentMethodId);
            builder.HasIndex(t => new { t.Source, t.ReferenceId });
        }
    }
}
