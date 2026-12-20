
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PurchaseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.PurchaseNumber)
            .IsUnique();

        builder.HasIndex(p => p.PurchaseDate);

        builder.HasIndex(p => p.SupplierId);

        builder.HasIndex(p => p.PaymentStatus);

        builder.HasIndex(p => p.Status);

        builder.Property(p => p.SubTotal)
            .HasPrecision(18, 2);

        builder.Property(p => p.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.TaxAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.PaidAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.DueAmount)
            .HasPrecision(18, 2);

        builder.Property(p => p.PaymentStatus)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Notes)
            .HasMaxLength(500);

        builder.Property(p => p.PurchaseDate)
            .IsRequired();

        builder.HasOne(p => p.Supplier)
            .WithMany(s => s.Purchases)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Items)
            .WithOne(i => i.Purchase)
            .HasForeignKey(i => i.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Payments)
            .WithOne(p => p.Purchase)
            .HasForeignKey(p => p.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
