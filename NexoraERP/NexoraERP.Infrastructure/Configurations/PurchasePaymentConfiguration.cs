
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class PurpZEAWYtiB6bJ16NuLbGCc6CZ6jJdKfb63
    : IEntityTypeConfiguration<PurchasePayment>
{
    public void Configure(EntityTypeBuilder<PurchasePayment> builder)
    {
        builder.ToTable("PurchasePayments");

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

        builder.HasIndex(p => p.PurchaseId);

        builder.HasIndex(p => p.PaymentDate);

        builder.HasOne(p => p.Purchase)
            .WithMany(p => p.Payments)
            .HasForeignKey(p => p.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
