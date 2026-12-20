
namespace NexoraERP.Application.DTOs.SaleReturns;

public class SaleReturnDto
{
    public int Id { get; set; }

    public string ReturnNumber { get; set; } = string.Empty;

    public int SaleId { get; set; }

    public DateTime ReturnDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public List<SaleReturnItemDto> Items { get; set; } = new();
}
