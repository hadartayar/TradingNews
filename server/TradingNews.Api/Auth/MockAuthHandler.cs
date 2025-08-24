using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace TradingNews.Api.Auth
{
    /// <summary>
    /// Very light-weight authentication handler.
    /// Accepts any non-empty Bearer token (e.g., "Bearer dev") and issues a generic identity.
    /// This is suitable for the assignment scope to satisfy [Authorize] requirements.
    /// </summary>
    public class MockAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public MockAuthHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder) : base(options, logger, encoder)
        { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var authHeader = Request.Headers.Authorization.ToString();
            string? token = null;

            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }
            else
            {
                token = Request.Query["access_token"];
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "demo-user"),
                new Claim(ClaimTypes.Name, "Demo User"),
                new Claim(ClaimTypes.Email, "demo@local")
            };
            var identity = new ClaimsIdentity(claims, MockAuthDefaults.Scheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, MockAuthDefaults.Scheme);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    public static class MockAuthDefaults
    {
        public const string Scheme = "Mock";
    }
}
