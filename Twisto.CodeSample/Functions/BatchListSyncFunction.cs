using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Twisto.CodeSample.DomainServices.Batches;

namespace Twisto.CodeSample.Functions;

public class BatchListSyncFunction
{
    private readonly IBatchIngestorService  _batchIngestorService;

    public BatchListSyncFunction(IBatchIngestorService batchIngestorService)
    {
        _batchIngestorService = batchIngestorService;
    }

    [Function(nameof(BatchListSyncFunction))]
    public async Task BatchListSyncAsync([TimerTrigger("%BatchListSyncCron%")] TimerInfo timer, ILogger log)
    {
        await _batchIngestorService.ImportDataAsync();
    }
}