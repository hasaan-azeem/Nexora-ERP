
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Infrastructure.Configurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Symbol)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(u => u.Name)
            .IsUnique();

        builder.HasIndex(u => u.Symbol)
            .IsUnique();

        builder.Property(u => u.Description)
            .HasMaxLength(200);

        builder.Property(u => u.IsActive)
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.RowVersion)
            .IsRowVersion();

        builder.HasMany(u => u.Products)
            .WithOne(p => p.Unit)
            .HasForeignKey(p => p.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
