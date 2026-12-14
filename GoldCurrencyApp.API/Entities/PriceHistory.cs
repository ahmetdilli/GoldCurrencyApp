namespace GoldCurrencyApp.API.Entities
{
    public sealed class PriceHistory
    {
        public long Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Buy { get; set; }

        public decimal Sell { get; set; }

        public string Currency { get; set; } = "TRY";

        public DateTime RecordedAt { get; set; }

        public string Source { get; set; } = string.Empty;
    }
}
