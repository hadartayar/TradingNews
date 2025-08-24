using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace TradingNews.Api.AuthJwt;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config)
    {
        // Bind JWT options from configuration
        services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
        var opts = new JwtOptions();
        config.GetSection(JwtOptions.SectionName).Bind(opts);

        // User store and token service
        services.AddSingleton<IUsersStore, InMemoryUsersStore>();
        services.AddSingleton<JwtTokenService>();

        // Signing key (required)
        var signingKey = opts.SigningKey ?? throw new InvalidOperationException("JwtOptions.SigningKey is missing");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));

        // Configure authentication & JWT bearer
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            o.RequireHttpsMetadata = false;
            o.SaveToken = true;

            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = opts.Issuer,

                ValidateAudience = true,
                ValidAudience = opts.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        });

        services.AddAuthorization();
        return services;
    }
}
