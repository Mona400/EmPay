using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Security;
using EmPay.Identity.Application;
using EmPay.Identity.Domain;
using EmPay.Identity.Features.Login;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace EmPay.Tests.Identity;

public class LoginHandlerTests
{
    private const string Password = "correct-password";

    private sealed class FakeUserRepository(User user) : IUserRepository
    {
        public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct) =>
            Task.FromResult(user.Email == normalizedEmail ? user : null);
    }

    private sealed class FakeTokenIssuer : ITokenIssuer
    {
        public AccessToken Issue(User user) => new("token", DateTimeOffset.UnixEpoch);
    }

    private static LoginHandler CreateHandler()
    {
        var hasher = new PasswordHasher<User>();
        var user = User.Create("hr@empay.local", "HR Admin", Roles.Hr);
        user.SetPasswordHash(hasher.HashPassword(user, Password));
        return new LoginHandler(new FakeUserRepository(user), hasher, new FakeTokenIssuer());
    }

    [Fact]
    public async Task CorrectPassword_ReturnsToken_AndIgnoresEmailCase()
    {
        var result = await CreateHandler().HandleAsync(new(" HR@EmPay.local ", Password), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(Roles.Hr, result.Value.Role);
    }

    [Fact]
    public async Task WrongPasswordAndUnknownEmail_GiveTheSameError()
    {
        var wrongPassword = await CreateHandler().HandleAsync(new("hr@empay.local", "nope"), CancellationToken.None);
        var unknownEmail = await CreateHandler().HandleAsync(new("who@empay.local", Password), CancellationToken.None);

        Assert.Equal(ErrorType.Unauthorized, wrongPassword.Error!.Type);
        Assert.Equal(wrongPassword.Error, unknownEmail.Error);
    }

    [Fact]
    public async Task MissingFields_AreValidationErrors()
    {
        var result = await CreateHandler().HandleAsync(new(null, ""), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal(2, result.Error.FieldErrors!.Count);
    }
}
