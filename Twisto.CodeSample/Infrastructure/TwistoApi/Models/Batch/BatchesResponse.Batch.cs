using System.Text.Json.Serialization;

namespace Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

public partial class BatchesResponse
{
    public class Batch
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;

        [JsonPropertyName("state")]
        public string State { get; set; } = null!;

        [JsonPropertyName("settlement_date")]
        public string SettlementDate { get; set; } = null!;

        [JsonPropertyName("amount")]
        public string Amount { get; set; }  = null!;

        [JsonPropertyName("order_amount")]
        public string OrderAmount { get; set; }  = null!;

        [JsonPropertyName("refund_amount")]
        public string RefundAmount { get; set; }  = null!;

        [JsonPropertyName("deduct_margin")]
        public bool? DeductMargin { get; set; }

        /// <summary>
        /// it is required and could be null at the same time in the documentation
        /// not clear
        /// </summary>
        [JsonPropertyName("margin_amount")]
        public string MarginAmount { get; set; }  = null!;
    }
}