using EmPay.Employees.Application;
using EmPay.Employees.Features.CreateEmployee;
using EmPay.Employees.Features.DeleteEmployee;
using EmPay.Employees.Features.GetEmployee;
using EmPay.Employees.Features.ListDepartments;
using EmPay.Employees.Features.ListEmployees;
using EmPay.Employees.Features.UpdateEmployee;
using EmPay.Employees.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmPay.Employees;

public static class EmployeesModule
{
    public static IServiceCollection AddEmployees(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EmployeesDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable(EmployeesDbContext.MigrationsTable)));
        services.AddScoped<IEmployeeRepository, SqlServerEmployeeRepository>();

        services.AddScoped<ListEmployeesHandler>();
        services.AddScoped<ListDepartmentsHandler>();
        services.AddScoped<GetEmployeeHandler>();
        services.AddScoped<CreateEmployeeHandler>();
        services.AddScoped<UpdateEmployeeHandler>();
        services.AddScoped<DeleteEmployeeHandler>();
        return services;
    }
}
