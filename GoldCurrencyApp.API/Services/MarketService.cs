using GoldCurrencyApp.API.DTOs;
using GoldCurrencyApp.API.ExternalModels;
using GoldCurrencyApp.API.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace GoldCurrencyApp.API.Services
{
    public class MarketService : IMarketService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _memoryCache;
        private const string CacheKey = "MARKET_OVERVIEW";

        private const string ApiUrl = "https://turkishlirarates.com/data/v1/rates.json";

        public MarketService(IHttpClientFactory httpClientFactory, IMemoryCache memoryCache)
        {
            _httpClient = httpClientFactory.CreateClient("MarketClient");
            _memoryCache = memoryCache;
        }

        public async Task<MarketResponseDto> GetMarketDataAsync(CancellationToken cancellationToken)
        {
            if (_memoryCache.TryGetValue(CacheKey, out MarketResponseDto cachedData) && cachedData != null)
            {
                return await Task.FromResult(cachedData);
            }

            var externalData = await _httpClient.GetFromJsonAsync<TurkishLiraRatesResponse>(ApiUrl, cancellationToken);

            if (externalData?.Market == null)
            {
                throw new Exception("Dış servisten piyasa verileri alınamadı.");
            }

            var market = externalData.Market;

            var result = new MarketResponseDto
            {
                UpdatedAt = market.Updated,
                CheckedAt = market.Checked,
                MarketStatus = market.Status,

                SourceName = externalData.Attribution?.Text
                         ?? "TurkishLiraRates",

                SourceUrl = externalData.Attribution?.Url
                        ?? "https://turkishlirarates.com/",

                Gold = market.GoldSilver
                .Where(x => x.Code.StartsWith(
                    "XAU_", StringComparison.OrdinalIgnoreCase))
                .Select(MapPrice)
                .ToList(),

                Currencies = market.Currencies
                .Select(MapPrice)
                .ToList()
            };

            _memoryCache.Set(CacheKey, result, TimeSpan.FromSeconds(30));

            return result ?? throw new Exception("Failed to retrieve market data.");
        }

        private static PriceDto MapPrice(ExternalPriceModel item)
        {
            return new PriceDto
            {
                Code = item.Code,

                Name = item.Name.TryGetValue("tr", out var name)
                    ? name
                    : item.Code,

                Unit = item.Unit,
                Currency = item.Currency,
                Buy = item.Buy,
                Sell = item.Sell,
                Change24h = item.Change24h,
                Time = item.Time,
                Fresh = item.Fresh
            };
        }
    }
}
