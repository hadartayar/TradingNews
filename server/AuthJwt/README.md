AuthJwt — Modular JWT Authentication for ASP.NET Core

This module provides a plug-and-play JWT authentication setup for ASP.NET Core project.

## NuGet Packages Required
Add the following to :`.csproj`:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.7" />
  <PackageReference Include="Microsoft.IdentityModel.Tokens" Version="7.5.1" />
</ItemGroup>
```

## appsettings.json
```json
"Jwt": {
  "Issuer": "TradingNews",
  "Audience": "TradingNewsClients",
  "SigningKey": "super-long-and-strong-signing-key-32-chars-minimum",
  "AccessTokenMinutes": 60
}
```

### (Recommended) Developer User-Secrets
```
cd server/TradingNews.Api
dotnet user-secrets set "Jwt:SigningKey" "YOUR_LONG_RANDOM_SECRET_>=32"
```

## Program.cs — Registering the Module
```csharp
using TradingNews.Api.AuthJwt;

builder.Services.AddControllers();
builder.Services.AddJwtAuth(builder.Configuration);

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

## Usage
### Login
```
POST /api/auth/login
{ "Email": "admin@demo.local", "Password": "Passw0rd!" }
```
You will receive an accessToken.
Use it in subsequent requests:```
Authorization: Bearer <accessToken>
```

### Register (Optional)
```
POST /api/auth/register
{ "Email": "new@demo.local", "Password": "Passw0rd!" }
```
Replacing the User Store with EF Core

By default, the module ships with an in-memory user store.
To use Entity Framework, implement your own IUsersStore and replace the registration:

In ServiceCollectionExtensions.cs change:
services.AddSingleton<IUsersStore, InMemoryUsersStore>();

To:
services.AddScoped<IUsersStore, EfUsersStore>();
