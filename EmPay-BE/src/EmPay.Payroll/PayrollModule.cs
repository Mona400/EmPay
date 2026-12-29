using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace EmPay.Payroll;

public static class PayrollModule
{
    public static IServiceCollection AddPayroll(this IServiceCollection services, PayrollOptions options)
    {
        services.AddSingleton(PayrollSettings.From(options));
        services.AddSingleton<PayrollCalculator>();
        services.AddScoped<GetPayslipHandler>();
        return services;
    }
}
