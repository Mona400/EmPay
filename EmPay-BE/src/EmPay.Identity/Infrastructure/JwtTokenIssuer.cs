using System.Security.Claims;
using EmPay.BuildingBlocks.Security;
using EmPay.Identity.Application;
using EmPay.Identity.Domain;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EmPay.Identity.Infrastructure;

public sealed class JwtTokenIssuer(JwtOptions options, TimeProvider time) : ITokenIssuer
{
    public AccessToken Issue(User user)
    {
        var now = time.GetUtcNow();
        var expiresAt = now.AddMinutes(options.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        if (user.EmployeeId is { } employeeId)
            claims.Add(new Claim(EmPayClaims.EmployeeId, employeeId.ToString()));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = new SigningCredentials(options.SigningKey, SecurityAlgorithms.HmacSha256)
        });

        return new AccessToken(token, expiresAt);
    }
}
