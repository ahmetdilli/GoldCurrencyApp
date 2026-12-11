using GoldCurrencyApp.API.Models;
using GoldCurrencyApp.API.Services.Interfaces;

namespace GoldCurrencyApp.API.Services
{
    public class ExternalMarketService : IExternalMarketService
    {
        public HttpClient _httpClient { get; }
        public ExternalMarketService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ExternalMarketClient");
        }


        public async Task<MarketResponse> GetRatesAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetFromJsonAsync<MarketResponse>
                ("https://api.apilayer.com/exchangerates_data/latest?base=USD",
                cancellationToken);


            return response ?? throw new Exception("Failed to retrieve market rates.");
        }
    }
}
