using EmPay.Api.Composition;
using EmPay.Employees;
using EmPay.Employees.Features;
using EmPay.Employees.Infrastructure;
using EmPay.Payroll;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using EmPay.Payroll.Features;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("EmPay")
    ?? throw new InvalidOperationException("ConnectionStrings:EmPay is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEmployees(connectionString);

var payrollOptions = builder.Configuration.GetSection("Payroll").Get<PayrollOptions>() ?? new PayrollOptions();
builder.Services.AddPayroll(payrollOptions);
builder.Services.AddScoped<IEmployeePayrollSource, EmployeePayrollSource>();

var allowedOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await EmployeeDatabase.InitializeAsync(scope.ServiceProvider.GetRequiredService<EmployeesDbContext>());
}

app.UseExceptionHandler();
app.UseCors("Frontend");

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));
app.MapEmployeeEndpoints();
app.MapPayrollEndpoints();

app.Run();
