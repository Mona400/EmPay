using EmPay.BuildingBlocks.Results;
using EmPay.Identity.Application;
using EmPay.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace EmPay.Identity.Features.Login;

public sealed record LoginRequest(string? Email, string? Password);

public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    string DisplayName,
    string Email,
    string Role,
    Guid? EmployeeId);

public sealed class LoginHandler(IUserRepository users, IPasswordHasher<User> hasher, ITokenIssuer tokens)
{
    public async Task<Result<LoginResponse>> HandleAsync(LoginRequest request, CancellationToken ct)
    {
        var errors = new ValidationErrors();
        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("email", "Email is required.");
        if (string.IsNullOrEmpty(request.Password))
            errors.Add("password", "Password is required.");
        if (errors.ToError() is { } error)
            return error;

        var user = await users.FindByEmailAsync(User.NormalizeEmail(request.Email!), ct);

        // Same answer for an unknown email and a wrong password, so nobody can discover which emails exist.
        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password!) == PasswordVerificationResult.Failed)
            return Error.Unauthorized("invalid_credentials", "Email or password is incorrect.");

        var token = tokens.Issue(user);
        return new LoginResponse(token.Value, token.ExpiresAt, user.DisplayName, user.Email, user.Role, user.EmployeeId);
    }
}
