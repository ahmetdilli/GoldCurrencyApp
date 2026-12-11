using System.Text.Json.Serialization;

namespace GoldCurrencyApp.API.ExternalModels
{
    public sealed class TurkishLiraRatesResponse
    {
        [JsonPropertyName("generated")]
        public DateTimeOffset Generated { get; set; }

        [JsonPropertyName("attribution")]
        public AttributionModel? Attribution { get; set; }

        [JsonPropertyName("market")]
        public MarketModel? Market { get; set; }
    }

    public class AttributionModel
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";

        [JsonPropertyName("url")]
        public string Url { get; set; } = "";
    }

    public class MarketModel
    {
        [JsonPropertyName("updated")]
        public DateTimeOffset Updated { get; set; }

        [JsonPropertyName("checked")]
        public DateTimeOffset Checked { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "";

        [JsonPropertyName("gold_silver")]
        public List<ExternalPriceModel> GoldSilver { get; set; } = [];

        [JsonPropertyName("currencies")]
        public List<ExternalPriceModel> Currencies { get; set; } = [];
    }

    public class ExternalPriceModel
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("name")]
        public Dictionary<string, string> Name { get; set; } = [];

        [JsonPropertyName("unit")]
        public string Unit { get; set; } = "";

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "";

        [JsonPropertyName("buy")]
        public decimal Buy { get; set; }

        [JsonPropertyName("sell")]
        public decimal Sell { get; set; }

        [JsonPropertyName("change_24h")]
        public decimal? Change24h { get; set; }

        [JsonPropertyName("time")]
        public DateTimeOffset Time { get; set; }

        [JsonPropertyName("fresh")]
        public bool Fresh { get; set; }

        [JsonPropertyName("sources")]
        public int Sources { get; set; }
    }
}
