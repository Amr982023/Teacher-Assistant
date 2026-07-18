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
    public class CashTransactionConfiguration : IEntityTypeConfiguration<CashTransaction>
    {
        public void Configure(EntityTypeBuilder<CashTransaction> builder)
        {
            builder.ToTable("CashTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.DateTime)
                .IsRequired();

            builder.Property(t => t.Direction)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(t => t.Source)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.BalanceAfter)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.Note)
                .HasMaxLength(500);

            // Deliberately no FK constraint here — ReferenceId can point at either
            // a Payment.Id or a Deduction.Id depending on Source, so it's a loose
            // pointer rather than a real foreign key.
            builder.Property(t => t.ReferenceId);

            builder.HasIndex(t => t.DateTime);
            builder.HasIndex(t => t.Id); // ledger reads order by Id descending
        }
    }
}
