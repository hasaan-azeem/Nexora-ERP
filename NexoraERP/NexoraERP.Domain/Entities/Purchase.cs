namespace NexoraERP.Domain.Entities;

public class Purchase
{
    public int Id { get; set; }

    public string PurchaseNumber { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal DueAmount { get; set; }

    public string PaymentStatus { get; set; } = "Paid";

    public string Status { get; set; } = "Received";

    public string? Notes { get; set; }

    public ICollection<PurchaseItem> Items { get; set; }
        = new List<PurchaseItem>();

    public ICollection<PurchasePayment> Payments { get; set; }
        = new List<PurchasePayment>();
}