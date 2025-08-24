using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TradingNews.Api.Data;
using TradingNews.Api.Models;

namespace TradingNews.Api.Services
{
    /// <summary>
    /// Background service that periodically fetches news from Polygon and enriches them.
    /// </summary>
    public class NewsIngestionService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly PolygonClient _polygon;
        private readonly SparklineGenerator _spark;
        private readonly ILogger<NewsIngestionService> _logger;
        private readonly IngestionOptions _options;

        public NewsIngestionService(
            IServiceProvider sp,
            PolygonClient polygon,
            SparklineGenerator spark,
            IOptions<IngestionOptions> options,
            ILogger<NewsIngestionService> logger)
        {
            _sp = sp;
            _polygon = polygon;
            _spark = spark;
            _logger = logger;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Run once on startup
            await IngestOnce(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                    await IngestOnce(stoppingToken);
                }
                catch (TaskCanceledException) when (stoppingToken.IsCancellationRequested) { }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ingestion loop error");
                }
            }
        }

        public async Task IngestOnce(CancellationToken ct)
        {
            try
            {
                if (!_polygon.IsConfigured)
                {
                    _logger.LogInformation("Skipping Polygon ingestion: API key not configured.");
                    return;
                }

                var toUtc = DateTime.UtcNow;
                var fromUtc = toUtc.AddHours(-Math.Max(1, _options.LookbackHours));

                _logger.LogInformation("Fetching Polygon news from {FromUtc} to {ToUtc}", fromUtc, toUtc);
                var news = await _polygon.GetNewsAsync(fromUtc, toUtc, ct: ct);

                if (news.Count == 0)
                {
                    _logger.LogInformation("No news returned from Polygon in this window.");
                    return;
                }

                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TradingNewsDbContext>();

                foreach (var item in news)
                {
                    // Deduplicate by ProviderId
                    if (await db.News.AnyAsync(n => n.ProviderId == item.Id, ct)) continue;

                    var symbols = item.Tickers != null && item.Tickers.Count > 0
                        ? string.Join(",", item.Tickers.Take(5)) // keep it short
                        : null;

                    string? sparkSvg = null;
                    var primary = item.Tickers?.FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(primary))
                    {
                        var closes = await _polygon.GetDailyClosesAsync(primary!, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, ct);
                        if (closes.Count > 1)
                        {
                            sparkSvg = _spark.GenerateDataUri(closes.Select(c => (double)c));
                        }
                    }

                    var entity = new NewsItem
                    {
                        ProviderId = item.Id,
                        Title = item.Title,
                        Summary = item.Description,
                        Url = item.Article_Url,
                        PublishedAt = item.Published_Utc,
                        Source = item.Publisher?.Name ?? "Polygon",
                        ImageUrl = item.Image_Url,
                        InstrumentSymbols = symbols,
                        SparklinePng = null,
                        SparklineSvg = sparkSvg,
                        CreatedAt = DateTime.UtcNow
                    };

                    db.News.Add(entity);
                }

                await db.SaveChangesAsync(ct);
                _logger.LogInformation("Ingestion completed. Saved new items.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IngestOnce failed.");
            }
        }
    }
}
