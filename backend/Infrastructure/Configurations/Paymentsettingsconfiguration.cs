using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Configurations
{
    public class PaymentSettingsConfiguration : IEntityTypeConfiguration<PaymentSettings>
    {
        public void Configure(EntityTypeBuilder<PaymentSettings> builder)
        {
            builder.ToTable("PaymentSettings");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DueDays).IsRequired().HasDefaultValue(7);
        }
    }
}