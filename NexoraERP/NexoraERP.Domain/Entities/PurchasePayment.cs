namespace NexoraERP.Domain.Entities;

public class PurchasePayment
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public Purchase Purchase { get; set; } = null!;

    public string PaymentMethod { get; set; } = "Cash";

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}