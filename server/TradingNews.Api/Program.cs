using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TradingNews.Api.Auth;
using TradingNews.Api.Data;
using TradingNews.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Bind options
builder.Services.Configure<PolygonOptions>(builder.Configuration.GetSection("Polygon"));
builder.Services.Configure<IngestionOptions>(builder.Configuration.GetSection("Ingestion"));


// EF Core (InMemory for the now)
builder.Services.AddDbContext<TradingNewsDbContext>(opt =>
{
    opt.UseInMemoryDatabase("trading-news-db");
});

// AuthN/Z - Mock scheme so we do not depend on real JWT for the assignment
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = MockAuthDefaults.Scheme;
        options.DefaultChallengeScheme = MockAuthDefaults.Scheme;
    })
    .AddScheme<AuthenticationSchemeOptions, MockAuthHandler>(MockAuthDefaults.Scheme, _ => { });

builder.Services.AddAuthorization();

// HttpClient for Polygon
builder.Services.AddHttpClient<PolygonClient>(client =>
{
    client.BaseAddress = new Uri("https://api.polygon.io");
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Services
builder.Services.AddSingleton<SparklineGenerator>();
builder.Services.AddHostedService<NewsIngestionService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(opt => opt.AddPolicy("AllowClient",
    p => p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// if you enabled CORS policy above, uncomment this as well:
app.UseCors("AllowClient");

// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed basic data if DB is empty and no Polygon API key is configured.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TradingNewsDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var apiKey = config.GetSection("Polygon")["ApiKey"] ?? string.Empty;
    SeedData.EnsureSeeded(db, hasPolygonKey: !string.IsNullOrWhiteSpace(apiKey));
}

app.Run();

