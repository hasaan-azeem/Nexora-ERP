namespace NexoraERP.Application.DTOs;

public class CustomerTransactionDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string? ReferenceNumber { get; set; }

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public decimal BalanceAfterTransaction { get; set; }

    public string? Description { get; set; }
}