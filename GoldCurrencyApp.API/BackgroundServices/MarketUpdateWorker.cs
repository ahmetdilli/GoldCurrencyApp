namespace GoldCurrencyApp.API.BackgroundServices
{
    public class MarketUpdateWorker : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
           return Task.CompletedTask;
        }
    }
}
