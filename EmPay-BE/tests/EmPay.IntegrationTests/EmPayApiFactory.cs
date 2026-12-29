using System.Net.Http.Headers;
using System.Net.Http.Json;
using EmPay.Employees.Infrastructure;
using EmPay.Identity.Domain;
using EmPay.Identity.Features.Login;
using EmPay.Identity.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace EmPay.IntegrationTests;

/// <summary>Starts the real API in memory. SQLite replaces SQL Server, so no database server is needed.</summary>
public sealed class EmPayApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string Password = "integration-test-password";

    private readonly SqliteConnection _employees = new("DataSource=:memory:");
    private readonly SqliteConnection _identity = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        builder.UseSetting("Database:MigrateOnStartup", "false");
        builder.UseSetting("ConnectionStrings:EmPay", "not-used");
        builder.UseSetting("Jwt:Key", "integration-test-key-with-more-than-32-characters");
        builder.ConfigureServices(services =>
        {
            UseSqlite<EmployeesDbContext>(services, _employees);
            UseSqlite<IdentityDbContext>(services, _identity);
        });
    }

    public async Task InitializeAsync()
    {
        await _employees.OpenAsync();
        await _identity.OpenAsync();

        await using var scope = Services.CreateAsyncScope();
        var employees = scope.ServiceProvider.GetRequiredService<EmployeesDbContext>();
        var identity = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await employees.Database.EnsureCreatedAsync();
        await identity.Database.EnsureCreatedAsync();

        await EmployeeDatabase.SeedAsync(employees, DateOnly.FromDateTime(DateTime.UtcNow));
        await DemoUsers.SeedAsync(
            identity, scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>(), Password, EmployeeSeed.DemoEmployeeId);
    }

    public async Task<HttpClient> SignInAsync(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, Password));
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.AccessToken);
        return client;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _employees.DisposeAsync();
        await _identity.DisposeAsync();
    }

    private static void UseSqlite<TContext>(IServiceCollection services, SqliteConnection connection) where TContext : DbContext
    {
        services.RemoveAll<DbContextOptions<TContext>>();
        services.RemoveAll<IDbContextOptionsConfiguration<TContext>>();
        services.AddDbContext<TContext>(options => options.UseSqlite(connection));
    }
}
