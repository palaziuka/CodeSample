namespace Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;

public class DbBatch
{
    public required string Id { get; set; } = null!;
    public string State { get; set; } = null!;
    public DateOnly SettlementDate { get; set; }
    public decimal Amount { get; set; }
    public decimal OrderAmount { get; set; }
    public decimal RefundAmount { get; set; }
    public bool? DeductMargin { get; set; }
    public decimal MarginAmount { get; set; }
    public DateTime SyncDate { get; set; } = DateTime.UtcNow;
}