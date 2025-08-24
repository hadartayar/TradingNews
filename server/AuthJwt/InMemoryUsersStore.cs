namespace TradingNews.Api.AuthJwt;

public class InMemoryUsersStore : IUsersStore
{
    private readonly Dictionary<string, AppUser> _users = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryUsersStore()
    {
        var hash = PasswordHasher.Hash("Passw0rd!");
        _users["admin@demo.local"] = new AppUser("1", "admin@demo.local", hash, new[] { "Admin" });
        _users["user@demo.local"]  = new AppUser("2", "user@demo.local",  hash, Array.Empty<string>());
    }

    public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(_users.TryGetValue(email, out var u) ? u : null);

    public Task<bool> CreateAsync(AppUser user, CancellationToken ct = default)
    {
        if (_users.ContainsKey(user.Email)) return Task.FromResult(false);
        _users[user.Email] = user;
        return Task.FromResult(true);
    }
}
