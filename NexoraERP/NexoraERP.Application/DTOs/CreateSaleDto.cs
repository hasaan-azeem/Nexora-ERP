
namespace NexoraERP.Application.DTOs;

public class CreateSaleDto
{
    public int? CustomerId { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    public decimal DiscountAmount { get; set; }

    public string? Notes { get; set; }

    public List<SaleItemDto> Items { get; set; } = new();

    public List<SalePaymentDto> Payments { get; set; } = new();
}
