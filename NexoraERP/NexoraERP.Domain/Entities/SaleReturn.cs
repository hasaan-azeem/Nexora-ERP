
namespace NexoraERP.Domain.Entities;

public class SaleReturn
{
    public int Id { get; set; }

    public string ReturnNumber { get; set; } = string.Empty;

    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = "Completed";

    public ICollection<SaleReturnItem> Items { get; set; }
        = new List<SaleReturnItem>();
}
