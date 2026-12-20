
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class SalePaymentConfiguration : IEntityTypeConfiguration<SalePayment>
{
    public void Configure(EntityTypeBuilder<SalePayment> builder)
    {
        builder.ToTable("SalePayments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaymentMethod)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(p => p.Notes)
            .HasMaxLength(300);

        builder.Property(p => p.PaymentDate)
            .IsRequired();

        builder.HasIndex(p => p.SaleId);

        builder.HasIndex(p => p.PaymentDate);

        builder.HasOne(p => p.Sale)
            .WithMany(s => s.Payments)
            .HasForeignKey(p => p.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
