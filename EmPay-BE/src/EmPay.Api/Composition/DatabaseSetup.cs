using EmPay.BuildingBlocks.Time;
using EmPay.Employees.Infrastructure;
using EmPay.Identity.Domain;
using EmPay.Identity.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmPay.Api.Composition;

internal static class DatabaseSetup
{
    /// <summary>
    /// Applies pending migrations, then adds sample data when Seed:DemoPassword is set.
    /// Set Database:MigrateOnStartup to false to run migrations as a separate deployment step.
    /// </summary>
    public static async Task PrepareDatabaseAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Database:MigrateOnStartup", true))
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var employees = services.GetRequiredService<EmployeesDbContext>();
        var identity = services.GetRequiredService<IdentityDbContext>();

        await employees.Database.MigrateAsync();
        await identity.Database.MigrateAsync();

        var demoPassword = app.Configuration["Seed:DemoPassword"];
        if (string.IsNullOrEmpty(demoPassword))
            return;

        await EmployeeDatabase.SeedAsync(employees, services.GetRequiredService<TimeProvider>().Today());
        await DemoUsers.SeedAsync(
            identity, services.GetRequiredService<IPasswordHasher<User>>(), demoPassword, EmployeeSeed.DemoEmployeeId);
    }
}
