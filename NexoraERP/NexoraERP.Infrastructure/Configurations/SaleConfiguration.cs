
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(s => s.InvoiceNumber)
            .IsUnique();

        builder.HasIndex(s => s.SaleDate);

        builder.HasIndex(s => s.CustomerId);

        builder.HasIndex(s => s.PaymentStatus);

        builder.HasIndex(s => s.Status);

        builder.Property(s => s.SubTotal)
            .HasPrecision(18, 2);

        builder.Property(s => s.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.TaxAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.PaidAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.DueAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.PaymentStatus)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.Notes)
            .HasMaxLength(500);

        builder.Property(s => s.SaleDate)
            .IsRequired();

        builder.HasOne(s => s.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(s => s.Items)
            .WithOne(i => i.Sale)
            .HasForeignKey(i => i.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Payments)
            .WithOne(p => p.Sale)
            .HasForeignKey(p => p.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
