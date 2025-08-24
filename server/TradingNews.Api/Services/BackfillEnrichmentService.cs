using Microsoft.EntityFrameworkCore;
using TradingNews.Api.Data;

namespace TradingNews.Api.Services
{
    /// <summary>
    /// Periodically backfills missing sparkline SVGs for news items.
    /// Prefers real market data via Polygon; falls back to a synthetic series.
    /// </summary>
    public class BackfillEnrichmentService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly SparklineGenerator _spark;
        private readonly PolygonClient _polygon;
        private readonly ILogger<BackfillEnrichmentService> _logger;

        public BackfillEnrichmentService(
            IServiceProvider sp,
            SparklineGenerator spark,
            PolygonClient polygon,
            ILogger<BackfillEnrichmentService> logger)
        {
            _sp = sp;
            _spark = spark;
            _polygon = polygon;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Run every 10 minutes
                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);

                    using var scope = _sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<TradingNewsDbContext>();

                    // Limit batch size to avoid long DB locks in larger stores
                    var missing = await db.News
                        .Where(n => string.IsNullOrEmpty(n.SparklineSvg))
                        .OrderByDescending(n => n.PublishedAt)
                        .Take(200)
                        .ToListAsync(stoppingToken);

                    if (missing.Count == 0)
                        continue;

                    int updated = 0;

                    foreach (var n in missing)
                    {
                        string? svg = null;

                        var primary = (n.InstrumentSymbols ?? string.Empty)
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .FirstOrDefault();

                        // Try real market data first if we have a symbol and Polygon is configured
                        if (!string.IsNullOrWhiteSpace(primary) && _polygon.IsConfigured)
                        {
                            var closes = await _polygon.GetDailyClosesAsync(
                                primary!, DateTime.UtcNow.AddDays(-60), DateTime.UtcNow, stoppingToken);

                            if (closes.Count > 1)
                            {
                                svg = _spark.GenerateDataUri(closes.Select(c => (double)c));
                            }
                        }

                        // Fallback to synthetic series to ensure the UI always displays a trend
                        if (svg is null)
                        {
                            svg = _spark.GenerateDataUri(_spark.GenerateSyntheticSeries(24, 100.0));
                        }

                        n.SparklineSvg = svg;
                        updated++;
                    }

                    if (updated > 0)
                    {
                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Backfilled {Count} items with sparkline.", updated);
                    }
                }
                catch (TaskCanceledException) when (stoppingToken.IsCancellationRequested) { }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "BackfillEnrichmentService loop error");
                }
            }
        }
    }
}
