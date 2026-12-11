using GoldCurrencyApp.API.Models;

namespace GoldCurrencyApp.API.Services.Interfaces
{
    public interface IExternalMarketService
    {
        Task<MarketResponse> GetRatesAsync(CancellationToken cancellationToken);
    }
}
