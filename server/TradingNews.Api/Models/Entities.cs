namespace TradingNews.Api.Models
{
    /// <summary>
    /// News entity saved in the DB.
    /// </summary>
    public class NewsItem
    {
        public int Id { get; set; }
        public string ProviderId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string Url { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; } // UTC
        public string Source { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        /// <summary>
        /// Comma-separated symbols list (e.g., "AAPL,MSFT").
        /// </summary>
        public string? InstrumentSymbols { get; set; }
        /// <summary>
        /// Legacy: PNG sparkline bytes as Base64 payload (kept for backward compatibility).
        /// </summary>
        public string? SparklinePng { get; set; }
        /// <summary>
        /// New: SVG sparkline as a full data URI ("data:image/svg+xml;base64,...").
        /// </summary>
        public string? SparklineSvg { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Subscription entity representing a user subscribing to symbols/news.
    /// </summary>
    public class Subscription
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Comma-separated symbols list (optional).
        /// </summary>
        public string? Symbols { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // DTOs for API responses/requests

    public record NewsDto(
        int Id,
        string ProviderId,
        string Title,
        string? Summary,
        string Url,
        DateTime PublishedAt,
        string Source,
        string? ImageUrl,
        string? InstrumentSymbols,
        string? SparklinePng,
        string? SparklineSvg
    );

    public class SubscribeRequest
    {
        public string Email { get; set; } = string.Empty;
        public string? Symbols { get; set; }
    }
}
