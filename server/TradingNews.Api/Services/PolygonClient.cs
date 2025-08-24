using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace TradingNews.Api.Services
{
    /// <summary>
    /// Simple Polygon API client for the assignment (news + daily aggregates).
    /// Uses direct HttpClient + manual retry with exponential backoff for resiliency.
    /// </summary>
    public class PolygonClient
    {
        private readonly HttpClient _http;
        private readonly PolygonOptions _options;
        private readonly ILogger<PolygonClient> _logger;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

        public PolygonClient(HttpClient http, IOptions<PolygonOptions> options, ILogger<PolygonClient> logger)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<IReadOnlyList<PolygonNewsItem>> GetNewsAsync(DateTime fromUtc, DateTime toUtc, int limit = 50, CancellationToken ct = default)
        {
            if (!IsConfigured)
            {
                return Array.Empty<PolygonNewsItem>();
            }

            // Polygon: /v2/reference/news?published_utc.gte=...&published_utc.lte=...&order=desc&limit=50
            var url = $"/v2/reference/news?published_utc.gte={Uri.EscapeDataString(fromUtc.ToString("o"))}" +
                      $"&published_utc.lte={Uri.EscapeDataString(toUtc.ToString("o"))}&order=desc&limit={limit}&apiKey={_options.ApiKey}";

            var resp = await SendWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, url), ct);
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Polygon news returned non-success status: {Status}", resp.StatusCode);
                return Array.Empty<PolygonNewsItem>();
            }

            using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var payload = await JsonSerializer.DeserializeAsync<PolygonNewsResponse>(stream, _jsonOptions, ct);
            return (payload?.Results) ?? new List<PolygonNewsItem>();
        }

        public async Task<IReadOnlyList<decimal>> GetDailyClosesAsync(string symbol, DateTime fromDateUtc, DateTime toDateUtc, CancellationToken ct = default)
        {
            if (!IsConfigured)
            {
                return Array.Empty<decimal>();
            }

            // Polygon: /v2/aggs/ticker/{symbol}/range/1/day/{from}/{to}?adjusted=true&sort=asc&limit=120
            var fromDate = fromDateUtc.ToString("yyyy-MM-dd");
            var toDate = toDateUtc.ToString("yyyy-MM-dd");
            var url = $"/v2/aggs/ticker/{Uri.EscapeDataString(symbol)}/range/1/day/{fromDate}/{toDate}?adjusted=true&sort=asc&limit=120&apiKey={_options.ApiKey}";

            var resp = await SendWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, url), ct);
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Polygon aggregates returned non-success status: {Status}", resp.StatusCode);
                return Array.Empty<decimal>();
            }

            using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var payload = await JsonSerializer.DeserializeAsync<PolygonAggsResponse>(stream, _jsonOptions, ct);
            if (payload?.Results == null) return Array.Empty<decimal>();
            return payload.Results.Select(r => r.C).Where(c => c.HasValue).Select(c => c!.Value).ToList();
        }

        private async Task<HttpResponseMessage> SendWithRetryAsync(Func<HttpRequestMessage> requestFactory, CancellationToken ct)
        {
            const int maxAttempts = 3;
            var delay = TimeSpan.FromMilliseconds(250);

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var req = requestFactory();
                try
                {
                    var resp = await _http.SendAsync(req, ct);
                    if ((int)resp.StatusCode == 429 || (int)resp.StatusCode >= 500)
                    {
                        if (attempt == maxAttempts) return resp;
                        _logger.LogWarning("Polygon request failed with {Status}. Retrying in {Delay} (attempt {Attempt}/{Max})",
                            resp.StatusCode, delay, attempt, maxAttempts);
                        await Task.Delay(delay, ct);
                        delay = TimeSpan.FromMilliseconds(delay.TotalMilliseconds * 2);
                        continue;
                    }
                    return resp;
                }
                catch (TaskCanceledException) when (!ct.IsCancellationRequested)
                {
                    if (attempt == maxAttempts) throw;
                    _logger.LogWarning("Polygon request timed out. Retrying in {Delay} (attempt {Attempt}/{Max})", delay, attempt, maxAttempts);
                    await Task.Delay(delay, ct);
                    delay = TimeSpan.FromMilliseconds(delay.TotalMilliseconds * 2);
                }
            }

            return new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable);
        }
    }

    // Polygon DTOs 

    public class PolygonNewsResponse
    {
        public List<PolygonNewsItem> Results { get; set; } = new();
    }

    public class PolygonNewsItem
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Article_Url { get; set; } = string.Empty;
        public string? Image_Url { get; set; }
        public DateTime Published_Utc { get; set; }
        public List<string>? Tickers { get; set; }
        public PolygonPublisher? Publisher { get; set; }
    }

    public class PolygonPublisher
    {
        public string? Name { get; set; }
        public string? Homepage_Url { get; set; }
        public string? Logo_Url { get; set; }
    }

    public class PolygonAggsResponse
    {
        public List<PolygonAggItem>? Results { get; set; }
    }

    public class PolygonAggItem
    {
        public decimal? C { get; set; } // close
        public long T { get; set; }     // timestamp
    }
}