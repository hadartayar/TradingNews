# TradingNews.Api (Server) — .NET 8 (SVG sparkline)

A lightweight server for ingesting trading news from Polygon, enriching items with a small ticker **SVG sparkline** (Data URI), and exposing an HTTP API.

**Client is assumed to already exist** — this repository focuses on the server only.

---

## Features
- **Hourly ingestion** from Polygon `/v2/reference/news` (configurable lookback window for the first run).
- **Enrichment**: generates a tiny **SVG** sparkline (Data URI) using the last ~30 days daily closes for a primary ticker.
- **Persistence**: EF Core InMemory (simple for the assignment).
- **API**:
  - `[Authorize] GET /api/news` — all news with pagination.
  - `[Authorize] GET /api/news/range?days=n` — since today and back *n* days (UTC).
  - `[Authorize] GET /api/news/by-instrument/{symbol}?limit=10`
  - `[Authorize] GET /api/news/search?text=...`
  - `[Authorize] POST /api/subscriptions` — create a subscription.
  - `[Authorize] GET /api/subscriptions?email=...` — list subscriptions (optional filter by email).
  - `[Public]   GET /api/public/latest` — latest items limited to **5 distinct instruments**.
- **Auth**: Minimal mock scheme that accepts any non-empty Bearer token (e.g., `Authorization: Bearer dev`).

> All code comments and this README are in **English** by request.  HTTPS is disabled by default for easy local runs.

---

## Requirements
- .NET 8 SDK
- Internet connectivity if you want real Polygon ingestion
- Optional: valid Polygon API key

---

## Configuration (User Secrets recommended)

```bash
cd server_svg/TradingNews.Api
dotnet user-secrets init
dotnet user-secrets set "Polygon:ApiKey" "YOUR_POLYGON_KEY"
dotnet user-secrets list
```

You can also set the key via env var:
```powershell
$env:Polygon__ApiKey = "YOUR_POLYGON_KEY"
```

Ingestion options (optional):
```json
"Ingestion": {
  "Symbols": "AAPL,MSFT,TSLA,NVDA,GOOGL,AMZN",
  "LookbackHours": 24
}
```

---

## Run (HTTP-only)

```bash
cd server_svg/TradingNews.Api
dotnet restore
dotnet run
```

Swagger:
- `http://localhost:5143/swagger`

If no Polygon API key is configured, the DB is **seeded** with a couple of items so the client can render something. Sparkline fields may be null for seed data.

---

## Authentication

All non-public endpoints require `Authorization: Bearer <any-non-empty-token>`.
For example:
```bash
curl "http://localhost:5143/api/news" -H "Authorization: Bearer dev"
```

---

## Example Calls

**All news (paginated):**
```bash
curl -H "Authorization: Bearer dev" "http://localhost:5143/api/news?page=1&pageSize=20"
```

**News from today – N days:**
```bash
curl -H "Authorization: Bearer dev" "http://localhost:5143/api/news/range?days=3"
```

**By instrument:**
```bash
curl -H "Authorization: Bearer dev" "http://localhost:5143/api/news/by-instrument/AAPL?limit=10"
```

**Search:**
```bash
curl -H "Authorization: Bearer dev" "http://localhost:5143/api/news/search?text=earnings"
```

**Create subscription:**
```bash
curl -X POST -H "Authorization: Bearer dev" -H "Content-Type: application/json"   -d '{ "email": "trader@example.com", "symbols": "AAPL,MSFT" }'   "http://localhost:5143/api/subscriptions"
```

**Public latest (no auth):**
```bash
curl "http://localhost:5143/api/public/latest"
```

---

## Notes
- Sparkline is now **SVG Data URI** — no external image libraries needed.
- Duplicates prevented by unique index on `ProviderId`.
- Ingestion runs once on startup and then hourly; first run looks back 24h by default.
- Primary symbol is `Tickers[0]` from Polygon.

---

## Roadmap
- Swap InMemory to SQL + migrations.
- Add sentiment scoring and category tagging.
- Add caching for hot queries.
- Add email notifications for subscriptions.
- Add proper JWT validation if needed.
