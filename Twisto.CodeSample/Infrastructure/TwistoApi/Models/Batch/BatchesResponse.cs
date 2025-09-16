using System.Text.Json.Serialization;

namespace Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

public partial class BatchesResponse
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("items")]
    public IReadOnlyList<Batch> Data { get; set; } = null!;
}