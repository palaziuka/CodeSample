using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;
using Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

namespace Twisto.CodeSample.Infrastructure.Batches.Services;

internal interface IDbBatchesConverter
{
    DbBatch Convert(BatchesResponse.Batch batch);
}