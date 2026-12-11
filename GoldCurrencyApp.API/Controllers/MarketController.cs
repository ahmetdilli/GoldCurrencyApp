using GoldCurrencyApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GoldCurrencyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketController : ControllerBase
    {
        private readonly IMarketService _marketService;

        public MarketController(IMarketService marketService)
        {
            _marketService = marketService;
        }


        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _marketService.GetMarketDataAsync(cancellationToken);

                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Piyasa veri sağlayıcısına ulaşılamıyor."
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(502, new
                {
                    message = "Piyasa verisi geçerli değil."
                });
            }
        }
    }
}
