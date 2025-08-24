using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradingNews.Api.Data;
using TradingNews.Api.Models;

namespace TradingNews.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NewsController : ControllerBase
    {
        private readonly TradingNewsDbContext _db;

        public NewsController(TradingNewsDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = _db.News.AsNoTracking().OrderByDescending(n => n.PublishedAt);
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(n => new NewsDto(n.Id, n.ProviderId, n.Title, n.Summary, n.Url, n.PublishedAt, n.Source, n.ImageUrl, n.InstrumentSymbols, n.SparklinePng, n.SparklineSvg))
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("range")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetInRange([FromQuery] int days = 0)
        {
            days = Math.Max(0, days);
            var cutoff = DateTime.UtcNow.Date.AddDays(-days);
            var query = _db.News.AsNoTracking()
                .Where(n => n.PublishedAt >= cutoff)
                .OrderByDescending(n => n.PublishedAt);

            var items = await query.Select(n => new NewsDto(n.Id, n.ProviderId, n.Title, n.Summary, n.Url, n.PublishedAt, n.Source, n.ImageUrl, n.InstrumentSymbols, n.SparklinePng, n.SparklineSvg))
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("by-instrument/{symbol}")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> GetByInstrument([FromRoute] string symbol, [FromQuery] int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(symbol)) return BadRequest("Symbol is required.");
            limit = Math.Clamp(limit, 1, 200);

            var symbolUpper = symbol.Trim().ToUpperInvariant();
            var items = await _db.News.AsNoTracking()
                .Where(n => (n.InstrumentSymbols ?? "").ToUpper().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Contains(symbolUpper))
                .OrderByDescending(n => n.PublishedAt)
                .Take(limit)
                .Select(n => new NewsDto(n.Id, n.ProviderId, n.Title, n.Summary, n.Url, n.PublishedAt, n.Source, n.ImageUrl, n.InstrumentSymbols, n.SparklinePng, n.SparklineSvg))
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<NewsDto>>> Search([FromQuery] string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return BadRequest("text query is required.");

            var t = text.Trim();
            var items = await _db.News.AsNoTracking()
                .Where(n => (n.Title.Contains(t) || (n.Summary ?? "").Contains(t)))
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => new NewsDto(n.Id, n.ProviderId, n.Title, n.Summary, n.Url, n.PublishedAt, n.Source, n.ImageUrl, n.InstrumentSymbols, n.SparklinePng, n.SparklineSvg))
                .ToListAsync();

            return Ok(items);
        }
    }
}
