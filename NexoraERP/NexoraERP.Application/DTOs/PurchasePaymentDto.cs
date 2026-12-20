namespace NexoraERP.Application.DTOs;

public class PurchasePaymentDto
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}