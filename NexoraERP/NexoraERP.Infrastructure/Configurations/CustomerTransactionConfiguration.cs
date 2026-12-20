
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class CustomerpZEAWYtiB6bJ16NuLbGCc6CZ6jJdKfb63
    : IEntityTypeConfiguration<CustomerTransaction>
{
    public void Configure(EntityTypeBuilder<CustomerTransaction> builder)
    {
        builder.ToTable("CustomerTransactions");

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

        builder.HasIndex(t => new { t.CustomerId, t.TransactionDate });

        builder.HasIndex(t => t.TransactionDate);

        builder.HasOne(t => t.Customer)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
