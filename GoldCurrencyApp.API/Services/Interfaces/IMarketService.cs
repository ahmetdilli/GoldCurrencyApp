using GoldCurrencyApp.API.DTOs;

namespace GoldCurrencyApp.API.Services.Interfaces
{
    public interface IMarketService
    {
        Task<MarketResponseDto> GetMarketDataAsync(CancellationToken cancellationToken);
    }
}
