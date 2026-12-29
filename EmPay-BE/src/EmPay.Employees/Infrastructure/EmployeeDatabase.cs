using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EmPay.Employees.Infrastructure;

public static class EmployeeDatabase
{
    /// <summary>Inserts the sample employees when the table is empty.</summary>
    public static async Task SeedAsync(EmployeesDbContext db, DateOnly today, CancellationToken ct = default)
    {
        if (await db.Employees.AnyAsync(ct))
            return;

        db.Employees.AddRange(EmployeeSeed.Build(today));
        await db.SaveChangesAsync(ct);
    }
}

/// <summary>Used only by the "dotnet ef" tool, so migrations can be created without running the API.</summary>
public sealed class EmployeesDbContextFactory : IDesignTimeDbContextFactory<EmployeesDbContext>
{
    public EmployeesDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<EmployeesDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EmPayDb;Trusted_Connection=True",
                sql => sql.MigrationsHistoryTable(EmployeesDbContext.MigrationsTable))
            .Options);
}
