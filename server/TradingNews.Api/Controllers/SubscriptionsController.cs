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
    public class SubscriptionsController : ControllerBase
    {
        private readonly TradingNewsDbContext _db;

        public SubscriptionsController(TradingNewsDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] SubscribeRequest req)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(req.Email))
                return BadRequest("Valid email is required.");

            var entity = new Subscription
            {
                Email = req.Email.Trim(),
                Symbols = string.IsNullOrWhiteSpace(req.Symbols) ? null : req.Symbols.Trim()
            };

            _db.Subscriptions.Add(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMine), new { email = entity.Email }, null);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subscription>>> GetMine([FromQuery] string? email = null)
        {
            var query = _db.Subscriptions.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(email))
            {
                var e = email.Trim();
                query = query.Where(s => s.Email == e);
            }
            var list = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return Ok(list);
        }
    }
}
