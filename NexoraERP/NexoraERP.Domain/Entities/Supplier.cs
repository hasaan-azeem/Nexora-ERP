namespace NexoraERP.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }

    public string SupplierCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public decimal CreditLimit { get; set; }

    public decimal CurrentBalance { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Purchase> Purchases { get; set; }
        = new List<Purchase>();

    public ICollection<SupplierTransaction> Transactions { get; set; }
        = new List<SupplierTransaction>();
}