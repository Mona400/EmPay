using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace EmPay.Identity.Infrastructure;

/// <summary>Bound from the "Jwt" section. The key is a secret, so it is never stored in appsettings.json.</summary>
public sealed class JwtOptions
{
    private const int MinimumKeyLength = 32;

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "EmPay";

    public string Audience { get; set; } = "EmPay";

    public int ExpiryMinutes { get; set; } = 60;

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Key));

    public void Validate()
    {
        if (Key.Length < MinimumKeyLength)
            throw new InvalidOperationException(
                $"Jwt:Key must have at least {MinimumKeyLength} characters. " +
                "Copy appsettings.Development.example.json to appsettings.Development.json, or set the Jwt__Key environment variable.");
    }
}
