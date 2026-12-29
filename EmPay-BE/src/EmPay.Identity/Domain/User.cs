namespace EmPay.Identity.Domain;

public sealed class User
{
    private User()
    {
    }

    public Guid Id { get; private init; }
    public string Email { get; private init; } = string.Empty;
    public string DisplayName { get; private init; } = string.Empty;
    public string Role { get; private init; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>The employee record this account belongs to. HR accounts can have none.</summary>
    public Guid? EmployeeId { get; private init; }

    public static User Create(string email, string displayName, string role, Guid? employeeId = null) => new()
    {
        Id = Guid.NewGuid(),
        Email = NormalizeEmail(email),
        DisplayName = displayName,
        Role = role,
        EmployeeId = employeeId
    };

    public void SetPasswordHash(string hash) => PasswordHash = hash;

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
