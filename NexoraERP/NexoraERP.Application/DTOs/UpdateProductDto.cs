
namespace NexoraERP.Application.DTOs;

public class UpdateProductDto
{
    public int Id { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public int BrandId { get; set; }

    public int UnitId { get; set; }

    public string? Description { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal TaxRate { get; set; }

    public decimal MinimumStockLevel { get; set; }

    public bool IsActive { get; set; }
}
