namespace Twisto.CodeSample.Infrastructure.TwistoApi.Services.Implementation;

internal class UrlBuilder : IUrlBuilder
{
    private const string BaseUrl = "https://api.twisto.pl/psp/smi/";
    
    public string GetBatchesUrl()
    {
        return $"{BaseUrl}batch";
    }
}