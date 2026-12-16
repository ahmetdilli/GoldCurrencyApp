
using GoldCurrencyApp.API.Data;
using GoldCurrencyApp.API.Entities;
using GoldCurrencyApp.API.Services.Interfaces;

namespace GoldCurrencyApp.API.Services.Background
{
    public class PriceHistoryBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PriceHistoryBackgroundService> _logger;

        // İlk aşamada 5 dakikada bir kayıt.
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

        public PriceHistoryBackgroundService(IServiceScopeFactory scopeFactory, ILogger<PriceHistoryBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Price History Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CollectPricesAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Price history collection failed.");
                }

                try
                {
                    await Task.Delay(Interval, stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            _logger.LogInformation("Price History Background Service stopped.");
        }

        private async Task CollectPricesAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var marketService = scope.ServiceProvider   // Uygulama ilk ayağa kalktığında Servisler henüz hazır değil o sebeple serviceprovider ile inject ediyoruz
                .GetRequiredService<IMarketService>();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>(); // DBContext single olduğu ve henüz hazır olmadığı için serviceprovider ile inject ediyoruz

            var marketData = await marketService.GetMarketDataAsync(cancellationToken);

            var prices = marketData.Gold
                .Concat(marketData.Currencies)
                .ToList();

            if (prices.Count == 0)
            {
                _logger.LogWarning("No market prices received. Skipping database save.");

                return;
            }

            var recordedAt = DateTime.UtcNow;

            var historyRecords = prices.Select(price =>
                new PriceHistory
                {
                    Code = price.Code,
                    Name = price.Name,
                    Buy = price.Buy,
                    Sell = price.Sell,
                    Currency = price.Currency,
                    RecordedAt = recordedAt,
                    Source = marketData.SourceName
                }).ToList();

            await dbContext.PriceHistories.AddRangeAsync(historyRecords, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "{Count} market prices saved at {RecordedAt}.",
                historyRecords.Count,
                recordedAt);
        }
    }
}
