using Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

namespace Twisto.CodeSample.Infrastructure.TwistoApi.Services;

internal interface ITwistoApiManager
{
    Task<IReadOnlyList<BatchesResponse.Batch>> GetBatchesAsync();
}   