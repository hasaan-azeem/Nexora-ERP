namespace NexoraERP.Domain.Entities;

public class Sale
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal DueAmount { get; set; }

    public string PaymentStatus { get; set; } = "Paid";

    public string Status { get; set; } = "Completed";

    public string? Notes { get; set; }

    public ICollection<SaleItem> Items { get; set; }
        = new List<SaleItem>();

    public ICollection<SalePayment> Payments { get; set; }
        = new List<SalePayment>();
}