
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class InventorpZEAWYtiB6bJ16NuLbGCc6CZ6jJdKfb63
    : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransactionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.Quantity)
            .HasPrecision(18, 3);

        builder.Property(t => t.StockBefore)
            .HasPrecision(18, 3);

        builder.Property(t => t.StockAfter)
            .HasPrecision(18, 3);

        builder.Property(t => t.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(t => t.Notes)
            .HasMaxLength(300);

        builder.Property(t => t.TransactionDate)
            .IsRequired();

        builder.HasIndex(t => new { t.ProductId, t.TransactionDate });

        builder.HasIndex(t => t.TransactionDate);

        builder.HasOne(t => t.Product)
            .WithMany(p => p.InventoryTransactions)
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
