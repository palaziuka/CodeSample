namespace Twisto.CodeSample.DomainServices.Batches;

public interface IBatchIngestorService
{
    Task ImportDataAsync();
}