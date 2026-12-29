using EmPay.Identity.Application;
using EmPay.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EmPay.Identity.Infrastructure;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public const string MigrationsTable = "__EFMigrationsHistory_Identity";

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Role).HasMaxLength(20).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(200).IsRequired();
        });
    }
}

public sealed class SqlServerUserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == normalizedEmail, ct);
}

/// <summary>Used only by the "dotnet ef" tool, so migrations can be created without running the API.</summary>
public sealed class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    public IdentityDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<IdentityDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EmPayDb;Trusted_Connection=True",
                sql => sql.MigrationsHistoryTable(IdentityDbContext.MigrationsTable))
            .Options);
}
