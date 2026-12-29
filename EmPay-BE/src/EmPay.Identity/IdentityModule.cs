using EmPay.BuildingBlocks.Security;
using EmPay.Identity.Application;
using EmPay.Identity.Domain;
using EmPay.Identity.Features.Login;
using EmPay.Identity.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace EmPay.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentity(this IServiceCollection services, string connectionString, JwtOptions jwt)
    {
        jwt.Validate();

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable(IdentityDbContext.MigrationsTable)));
        services.AddScoped<IUserRepository, SqlServerUserRepository>();
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton(jwt);
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
        services.AddScoped<LoginHandler>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = jwt.SigningKey,
                ClockSkew = TimeSpan.FromSeconds(30)
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.HrOnly, policy => policy.RequireRole(Roles.Hr));

        return services;
    }
}
