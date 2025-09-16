using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;
using Twisto.CodeSample.Infrastructure.Batches.Services;
using Twisto.CodeSample.Infrastructure.TwistoApi.Services;

namespace Twisto.CodeSample.DomainServices.Batches;

internal class BatchIngestorService : IBatchIngestorService
{
    private readonly ITwistoApiManager _twistoApiManager;
    private readonly IDbBatchesConverter _dbBatchesConverter;
    private readonly IBatchesRepository _batchesRepository;

    public BatchIngestorService(
        ITwistoApiManager twistoApiManager, 
        IDbBatchesConverter dbBatchesConverter, 
        IBatchesRepository batchesRepository)
    {
        _twistoApiManager = twistoApiManager;
        _dbBatchesConverter = dbBatchesConverter;
        _batchesRepository = batchesRepository;
    }

    public async Task ImportDataAsync()
    {
        var dbBatches = await GetDbBatchesAsync();
        
        await _batchesRepository.SaveAsync(dbBatches);   
    }
    
    private async Task<IReadOnlyList<DbBatch>> GetDbBatchesAsync()
    {
        var batches = await _twistoApiManager.GetBatchesAsync();
        
        var dbBatches = batches
            .Select(_dbBatchesConverter.Convert)
            .ToList();
        
        return dbBatches;
    }
}