namespace TradingNews.Api.AuthJwt;

public record AppUser(string Id, string Email, string PasswordHash, string[] Roles);

public interface IUsersStore
{
    Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> CreateAsync(AppUser user, CancellationToken ct = default);
}
