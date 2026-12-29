using EmPay.Identity.Domain;

namespace EmPay.Identity.Application;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct);
}

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

public interface ITokenIssuer
{
    AccessToken Issue(User user);
}
