using Microsoft.EntityFrameworkCore;
using TradingNews.Api.Models;

namespace TradingNews.Api.Data
{
    public class TradingNewsDbContext : DbContext
    {
        public TradingNewsDbContext(DbContextOptions<TradingNewsDbContext> options) : base(options) { }

        public DbSet<NewsItem> News => Set<NewsItem>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NewsItem>(e =>
            {
                e.HasKey(n => n.Id);
                e.HasIndex(n => n.ProviderId).IsUnique();
                e.HasIndex(n => n.PublishedAt);
                e.Property(n => n.Title).HasMaxLength(500);
                e.Property(n => n.Source).HasMaxLength(200);
                e.Property(n => n.InstrumentSymbols).HasMaxLength(400);
            });

            modelBuilder.Entity<Subscription>(e =>
            {
                e.HasKey(s => s.Id);
                e.HasIndex(s => s.Email);
                e.Property(s => s.Email).HasMaxLength(320).IsRequired();
                e.Property(s => s.Symbols).HasMaxLength(400);
            });
        }
    }

    public static class SeedData
    {
        /// <summary>
        /// Seed a few records to help the client render even without a Polygon API key.
        /// </summary>
        public static void EnsureSeeded(TradingNewsDbContext db, bool hasPolygonKey)
        {
            if (!db.News.Any() && !hasPolygonKey)
            {
                db.News.AddRange(
                    new NewsItem
                    {
                        ProviderId = "seed-1",
                        Title = "AAPL hits a quarterly high",
                        Summary = "Apple shares gained after an earnings beat.",
                        Url = "https://example.com/aapl",
                        PublishedAt = DateTime.UtcNow.AddHours(-2),
                        Source = "SeedWire",
                        ImageUrl = "https://placehold.co/600x300",
                        InstrumentSymbols = "AAPL",
                        SparklinePng = null,
                        SparklineSvg = null,
                        CreatedAt = DateTime.UtcNow
                    },
                    new NewsItem
                    {
                        ProviderId = "seed-2",
                        Title = "MSFT announces new AI features",
                        Summary = "Microsoft expands Copilot integrations across its products.",
                        Url = "https://example.com/msft",
                        PublishedAt = DateTime.UtcNow.AddHours(-3),
                        Source = "SeedWire",
                        ImageUrl = "https://placehold.co/600x300",
                        InstrumentSymbols = "MSFT",
                        SparklinePng = null,
                        SparklineSvg = null,
                        CreatedAt = DateTime.UtcNow
                    }
                );
                db.SaveChanges();
            }
        }
    }
}
