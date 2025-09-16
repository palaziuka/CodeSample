using System.Text.Json.Serialization;
using Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

namespace Twisto.CodeSample.Infrastructure.TwistoApi.Utilities;

[JsonSerializable(typeof(BatchesResponse))]
internal partial class TwistoModelsSerializerContext : JsonSerializerContext;