using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TradingNews.Api.AuthJwt;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    public record LoginRequest(string Email, string Password);
    public record TokenResponse(string AccessToken, string TokenType, int ExpiresInSeconds);

    private readonly IUsersStore _users;
    private readonly JwtTokenService _tokens;
    private readonly JwtOptions _opts;

    public AuthController(IUsersStore users, JwtTokenService tokens, Microsoft.Extensions.Options.IOptions<JwtOptions> opts)
    {
        _users = users;
        _tokens = tokens;
        _opts = opts.Value;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var user = await _users.FindByEmailAsync(req.Email, ct);
        if (user is null || !PasswordHasher.Verify(req.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var jwt = _tokens.CreateAccessToken(user);
        return Ok(new TokenResponse(jwt, "Bearer", _opts.AccessTokenMinutes * 60));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] LoginRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Email/password required");
        var ok = await _users.CreateAsync(
            new AppUser(Guid.NewGuid().ToString(), req.Email, PasswordHasher.Hash(req.Password), Array.Empty<string>()),
            ct);
        return ok ? Ok(new { message = "Registered" }) : Conflict("Email already exists");
    }
}
