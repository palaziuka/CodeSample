using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;

namespace Twisto.CodeSample.Infrastructure.Batches.DbContext.Config;

public class DbBatchEntityTypeConfiguration : IEntityTypeConfiguration<DbBatch>
{
    public void Configure(EntityTypeBuilder<DbBatch> builder)
    {
        builder.ToTable("Batches", "integration");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("id")
            .HasMaxLength(127)
            .IsRequired();
        
        builder.Property(b => b.State)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("state");

        builder.Property(b => b.SettlementDate)
            .IsRequired()
            .HasColumnName("settlement_date");

        builder.Property(b => b.Amount)
            .IsRequired()
            .HasColumnName("amount");

        builder.Property(b => b.OrderAmount)
            .IsRequired()
            .HasColumnName("order_amount");

        builder.Property(b => b.RefundAmount)
            .IsRequired()
            .HasColumnName("refund_amount");

        builder.Property(b => b.DeductMargin)
            .HasColumnName("deduct_margin");

        builder.Property(b => b.MarginAmount)
            .IsRequired()
            .HasColumnName("margin_amount");
        
        builder.Property(b => b.SyncDate)
            .HasColumnName("sync_date") 
            .IsRequired();
    }
}