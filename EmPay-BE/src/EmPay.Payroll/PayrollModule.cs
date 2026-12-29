using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using EmPay.Payroll.Domain.Deductions;
using Microsoft.Extensions.DependencyInjection;

namespace EmPay.Payroll;

public static class PayrollModule
{
    public static IServiceCollection AddPayroll(this IServiceCollection services, PayrollOptions options)
    {
        services.AddSingleton(PayrollSettings.From(options));

        // The payslip shows deductions in this order.
        services.AddSingleton<IPayrollDeduction, IncomeTaxDeduction>();
        services.AddSingleton<IPayrollDeduction, SocialInsuranceDeduction>();
        services.AddSingleton<IPayrollDeduction, OtherDeduction>();

        services.AddSingleton<PayrollCalculator>();
        services.AddScoped<GetPayslipHandler>();
        services.AddScoped<GetDashboardHandler>();
        return services;
    }
}
