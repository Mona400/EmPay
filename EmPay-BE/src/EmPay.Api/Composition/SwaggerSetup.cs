using Microsoft.OpenApi.Models;

namespace EmPay.Api.Composition;

internal static class SwaggerSetup
{
    public static IServiceCollection AddEmPaySwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        return services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "EmPay API",
                Version = "v1",
                Description = "Employee management and payroll calculation. Sign in with POST /api/v1/auth/login, " +
                              "then press Authorize and paste the access token."
            });

            var bearer = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Paste only the token, without the word Bearer.",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            options.AddSecurityDefinition("Bearer", bearer);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = [] });
        });
    }
}
