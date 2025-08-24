namespace TradingNews.Api.AuthJwt;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "TradingNews";
    public string Audience { get; set; } = "TradingNewsClients";
    public string SigningKey { get; set; } = "mysupersecretkeymysupersecretkey123456"; // >= 32 chars
    public int AccessTokenMinutes { get; set; } = 60;
}
