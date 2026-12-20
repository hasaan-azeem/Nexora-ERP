
namespace NexoraERP.Domain.Entities;

public class Unit
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Symbol { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // SQL Server concurrency token
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
