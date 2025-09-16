using Microsoft.EntityFrameworkCore;
using Twisto.CodeSample.DomainServices.Batches;
using Twisto.CodeSample.Infrastructure.Batches.DbContext;
using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;

namespace Twisto.CodeSample.Infrastructure.Batches.Services.Implementation;

internal class BatchesRepository : IBatchesRepository
{
    private readonly IDbContextFactory<BatchDbContext> _dbContextFactory;

    public BatchesRepository(IDbContextFactory<BatchDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task SaveAsync(IReadOnlyList<DbBatch> dbBatches)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        foreach (var dbBatch in dbBatches)
        {
            if (!await context.Batches.AnyAsync(b => b.Id == dbBatch.Id))
            {
                await context.Batches.AddAsync(dbBatch);
            }
        }
        
        await context.SaveChangesAsync();
    }
}