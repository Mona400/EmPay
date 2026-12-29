using System.Text.Json.Serialization;
using EmPay.Api.Composition;
using EmPay.Employees;
using EmPay.Employees.Features;
using EmPay.Identity;
using EmPay.Identity.Features;
using EmPay.Identity.Infrastructure;
using EmPay.Payroll;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using EmPay.Payroll.Features;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

if (!builder.Environment.IsDevelopment())
    builder.Logging.ClearProviders().AddJsonConsole();

var connectionString = configuration.GetConnectionString("EmPay")
    ?? throw new InvalidOperationException("ConnectionStrings:EmPay is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEmPaySwagger();

builder.Services.AddEmployees(connectionString);
builder.Services.AddIdentity(connectionString, configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions());
builder.Services.AddPayroll(configuration.GetSection("Payroll").Get<PayrollOptions>() ?? new PayrollOptions());
builder.Services.AddScoped<IEmployeePayrollSource, EmployeePayrollSource>();

var allowedOrigins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"];
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

await app.PrepareDatabaseAsync();

// Unhandled errors and empty error responses (such as 401) all become Problem Details.
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = exception => exception is BadHttpRequestException badRequest
        ? badRequest.StatusCode
        : StatusCodes.Status500InternalServerError
});
app.UseStatusCodePages();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "EmPay API v1"));
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" })).WithTags("Health").WithSummary("Check that the API is running");
app.MapAuthEndpoints();
app.MapEmployeeEndpoints();
app.MapPayrollEndpoints();

app.Run();

/// <summary>Lets the integration tests start the API.</summary>
public partial class Program;
