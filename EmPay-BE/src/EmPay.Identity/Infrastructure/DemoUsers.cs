using EmPay.BuildingBlocks.Security;
using EmPay.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmPay.Identity.Infrastructure;

public static class DemoUsers
{
    public const string HrEmail = "hr@empay.local";
    public const string EmployeeEmail = "omar.hassan@empay.local";

    /// <summary>Creates one account per role when the table is empty.</summary>
    public static async Task SeedAsync(
        IdentityDbContext db, IPasswordHasher<User> hasher, string password, Guid employeeId, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(ct))
            return;

        User[] users =
        [
            User.Create(HrEmail, "HR Admin", Roles.Hr),
            User.Create(EmployeeEmail, "Omar Hassan", Roles.Employee, employeeId)
        ];

        foreach (var user in users)
            user.SetPasswordHash(hasher.HashPassword(user, password));

        db.Users.AddRange(users);
        await db.SaveChangesAsync(ct);
    }
}
