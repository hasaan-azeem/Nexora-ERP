
namespace NexoraERP.Application.DTOs.SaleReturns;

public class CreateSaleReturnDto
{
    public int SaleId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public List<CreateSaleReturnItemDto> Items { get; set; } = new();
}
