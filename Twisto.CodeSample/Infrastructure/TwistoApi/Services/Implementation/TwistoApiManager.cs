using System.Net.Http.Headers;
using System.Text.Json;
using Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;
using Twisto.CodeSample.Infrastructure.TwistoApi.Utilities;

namespace Twisto.CodeSample.Infrastructure.TwistoApi.Services.Implementation;

internal class TwistoApiManager : ITwistoApiManager
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IUrlBuilder _urlBuilder;
    private readonly IAuthenticationService _authenticationService;

    public TwistoApiManager(
        IUrlBuilder urlBuilder,
        IHttpClientFactory httpClientFactory, 
        IAuthenticationService authenticationService)
    {
        _urlBuilder = urlBuilder;
        _httpClientFactory = httpClientFactory;
        _authenticationService = authenticationService;
    }

    public async Task<IReadOnlyList<BatchesResponse.Batch>> GetBatchesAsync()
    {
        var url = _urlBuilder.GetBatchesUrl();
        var token = _authenticationService.GetBearerAuthString();
        var httpClient = _httpClientFactory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("Accept", "application/json");
        
        var response = await httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var contentStream = await response.Content.ReadAsStreamAsync();
        var batchesResponse = await JsonSerializer.DeserializeAsync(contentStream, TwistoModelsSerializerContext.Default.BatchesResponse);

        return batchesResponse?.Data ?? [];
    }
}