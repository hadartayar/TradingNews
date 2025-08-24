using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradingNews.Api.Data;
using TradingNews.Api.Models;

namespace TradingNews.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicController : ControllerBase
    {
        private readonly TradingNewsDbContext _db;

        public PublicController(TradingNewsDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Public endpoint: latest news for up to 5 distinct instruments.
        /// </summary>
        [HttpGet("latest")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetLatestDistinct()
        {
            var items = await _db.News.AsNoTracking()
                .OrderByDescending(n => n.PublishedAt)
                .ToListAsync();

            var result = new List<NewsDto>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var n in items)
            {
                var firstSymbol = (n.InstrumentSymbols ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();

                var key = firstSymbol ?? $"no-symbol-{n.Id}";
                if (seen.Contains(key)) continue;

                seen.Add(key);
                result.Add(new NewsDto(n.Id, n.ProviderId, n.Title, n.Summary, n.Url, n.PublishedAt, n.Source, n.ImageUrl, n.InstrumentSymbols, n.SparklinePng, n.SparklineSvg));

                if (result.Count == 5) break;
            }

            return Ok(result);
        }
    }
}
