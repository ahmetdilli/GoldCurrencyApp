using GoldCurrencyApp.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoldCurrencyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceHistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PriceHistoryController(ApplicationDbContext context)
        {
           _context = context;
        }

        // GET: api/PriceHistory
        // Son 500 kaydı getirir.
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var history = await _context.PriceHistories
                .AsNoTracking()
                .OrderByDescending(x => x.RecordedAt)
                .Take(500)
                .ToListAsync(cancellationToken);

            return Ok(history);
        }

        // GET: api/PriceHistory/XAU_GRAM
        // Gram altının son 1 günlük geçmişini getirir.

        // PriceHistory/USD?range=1w
        // USD kodunun son 1 haftalık geçmişini getirir.
        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(
            string code,
            [FromQuery] string range = "1d",
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var startDate = range.ToLowerInvariant() switch
            {
                "1d" => now.AddDays(-1),
                "1w" => now.AddDays(-7),
                "1m" => now.AddMonths(-1),
                "1y" => now.AddYears(-1),
                _ => (DateTime?)null
            };

            if (startDate == null)
            {
                return BadRequest(new
                {
                    message = "Geçersiz tarih aralığı. 1d, 1w, 1m veya 1y kullanın."
                });
            }

            var history = await _context.PriceHistories
                .AsNoTracking()
                .Where(x =>
                    x.Code == code &&
                    x.RecordedAt >= startDate.Value)
                .OrderBy(x => x.RecordedAt)
                .ToListAsync(cancellationToken);

            if (history.Count == 0)
            {
                return NotFound(new
                {
                    message = "Bu kod için belirtilen tarih aralığında kayıt bulunamadı."
                });
            }

            return Ok(new
            {
                code,
                range,
                history
            });
        }
    }
}
