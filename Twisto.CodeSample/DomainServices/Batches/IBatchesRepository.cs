using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;

namespace Twisto.CodeSample.DomainServices.Batches;

public interface IBatchesRepository
{
    Task SaveAsync(IReadOnlyList<DbBatch> dbBatches);
}