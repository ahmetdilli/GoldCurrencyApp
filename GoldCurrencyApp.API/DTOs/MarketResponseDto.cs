namespace GoldCurrencyApp.API.DTOs
{
    public sealed class MarketResponseDto
    {
        public DateTimeOffset UpdatedAt { get; set; }

        public DateTimeOffset CheckedAt { get; set; }

        public string MarketStatus { get; set; } = "";

        public string SourceName { get; set; } = "";

        public string SourceUrl { get; set; } = "";

        public List<PriceDto> Gold { get; set; } = [];

        public List<PriceDto> Currencies { get; set; } = [];
    }

    public class PriceDto
    {
        public string Code { get; set; } = "";

        public string Name { get; set; } = "";

        public string Unit { get; set; } = "";

        public string Currency { get; set; } = "";

        public decimal Buy { get; set; }

        public decimal Sell { get; set; }

        public decimal? Change24h { get; set; }

        public DateTimeOffset Time { get; set; }

        public bool Fresh { get; set; }
    }
}
