namespace NexoraERP.Domain.Entities;

public class SaleReturnItem
{
    public int Id { get; set; }

    public int SaleReturnId { get; set; }
    public SaleReturn SaleReturn { get; set; } = null!;

    // Original sale line being returned
    public int SaleItemId { get; set; }
    public SaleItem SaleItem { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }
}