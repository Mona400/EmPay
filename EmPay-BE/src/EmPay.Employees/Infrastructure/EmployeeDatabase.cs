using Microsoft.EntityFrameworkCore;

namespace EmPay.Employees.Infrastructure;

/// <summary>
/// Creates the SQL Server schema on first run and inserts sample employees into an empty table.
/// Replace EnsureCreated with EF Core migrations once the schema starts changing.
/// </summary>
public static class EmployeeDatabase
{
    public static async Task InitializeAsync(EmployeesDbContext db, CancellationToken ct = default)
    {
        await db.Database.EnsureCreatedAsync(ct);

        if (await db.Employees.AnyAsync(ct))
            return;

        db.Employees.AddRange(EmployeeSeed.Build(DateOnly.FromDateTime(DateTime.UtcNow)));
        await db.SaveChangesAsync(ct);
    }
}
