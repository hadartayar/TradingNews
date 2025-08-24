using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace TradingNews.Api.AuthJwt;

public class JwtTokenService
{
    private readonly JwtOptions _opts;
    private readonly SigningCredentials _creds;

    public JwtTokenService(IOptions<JwtOptions> opts)
    {
        _opts = opts.Value;
        var rawKeyS = _opts.SigningKey ?? "";
        var keyHashS = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawKeyS)));
        Console.WriteLine("JWT Signer   KeyHash=" + keyHashS);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.SigningKey));
        _creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    public string CreateAccessToken(AppUser user)
    {
        var now = DateTime.UtcNow;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.Email),
        };
        foreach (var r in user.Roles) claims.Add(new Claim(ClaimTypes.Role, r));

        var token = new JwtSecurityToken(
            issuer: _opts.Issuer,
            audience: _opts.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_opts.AccessTokenMinutes),
            signingCredentials: _creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
