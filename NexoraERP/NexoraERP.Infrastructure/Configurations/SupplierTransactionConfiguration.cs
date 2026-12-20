
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class SupplierpZEAWYtiB6bJ16NuLbGCc6CZ6jJdKfb63
    : IEntityTypeConfiguration<SupplierTransaction>
{
    public void Configure(EntityTypeBuilder<SupplierTransaction> builder)
    {
        builder.ToTable("SupplierTransactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransactionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(t => t.DebitAmount)
            .HasPrecision(18, 2);

        builder.Property(t => t.CreditAmount)
            .HasPrecision(18, 2);

        builder.Property(t => t.BalanceAfterTransaction)
            .HasPrecision(18, 2);

        builder.Property(t => t.Description)
            .HasMaxLength(300);

        builder.Property(t => t.TransactionDate)
            .IsRequired();

        builder.HasIndex(t => new { t.SupplierId, t.TransactionDate });

        builder.HasIndex(t => t.TransactionDate);

        builder.HasOne(t => t.Supplier)
            .WithMany(s => s.Transactions)
            .HasForeignKey(t => t.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
