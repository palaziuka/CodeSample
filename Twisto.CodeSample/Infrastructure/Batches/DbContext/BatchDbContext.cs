using Microsoft.EntityFrameworkCore;
using Twisto.CodeSample.Infrastructure.Batches.DbContext.Config;
using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;

namespace Twisto.CodeSample.Infrastructure.Batches.DbContext;

internal class BatchDbContext: Microsoft.EntityFrameworkCore.DbContext
{
    public BatchDbContext(DbContextOptions<BatchDbContext> options) : base(options)
    {
    }

    public DbSet<DbBatch> Batches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new DbBatchEntityTypeConfiguration());
    }
}