
namespace NexoraERP.Application.DTOs;

public class CreatePurchaseDto
{
    public int SupplierId { get; set; }

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

    public decimal DiscountAmount { get; set; }

    public string? Notes { get; set; }

    public List<PurchaseItemDto> Items { get; set; } = new();

    public List<PurchasePaymentDto> Payments { get; set; } = new();
}
