using EmPay.Employees.Domain;
using Microsoft.EntityFrameworkCore;

namespace EmPay.Employees.Infrastructure;

public sealed class EmployeesDbContext(DbContextOptions<EmployeesDbContext> options) : DbContext(options)
{
    /// <summary>Each module keeps its own migration history, so modules can change their tables independently.</summary>
    public const string MigrationsTable = "__EFMigrationsHistory_Employees";

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(employee => employee.Id);

            entity.Property(employee => employee.FullName).HasMaxLength(EmployeeValidator.NameMaxLength).IsRequired();
            entity.Property(employee => employee.Email).HasMaxLength(EmployeeValidator.EmailMaxLength).IsRequired();
            entity.HasIndex(employee => employee.Email).IsUnique();
            entity.Property(employee => employee.JobTitle).HasMaxLength(EmployeeValidator.TitleMaxLength).IsRequired();
            entity.Property(employee => employee.Department).HasMaxLength(EmployeeValidator.DepartmentMaxLength).IsRequired();
            entity.Property(employee => employee.HireDate).HasColumnType("date");
            entity.Property(employee => employee.BaseSalary).HasPrecision(18, 2);
            entity.Property(employee => employee.MonthlyAllowances).HasPrecision(18, 2);
            entity.Property(employee => employee.OtherDeductions).HasPrecision(18, 2);
            entity.Property(employee => employee.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}
