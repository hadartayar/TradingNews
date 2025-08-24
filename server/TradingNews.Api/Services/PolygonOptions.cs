namespace TradingNews.Api.Services
{
    /// <summary>
    /// App configuration section for Polygon.
    /// </summary>
    public class PolygonOptions
    {
        public string? ApiKey { get; set; }
    }

    /// <summary>
    /// Options for the ingestion job.
    /// </summary>
    public class IngestionOptions
    {
        public string Symbols { get; set; } = "AAPL,MSFT,TSLA,NVDA,GOOGL,AMZN";
        public int LookbackHours { get; set; } = 24;
    }
}
