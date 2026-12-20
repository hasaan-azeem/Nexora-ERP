namespace NexoraERP.Application.DTOs;

public class InventoryTransactionDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal StockBefore { get; set; }

    public decimal StockAfter { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}