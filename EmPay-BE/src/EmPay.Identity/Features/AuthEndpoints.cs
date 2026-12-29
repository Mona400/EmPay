using EmPay.BuildingBlocks.Http;
using EmPay.Identity.Features.Login;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EmPay.Identity.Features;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/login", async (LoginRequest body, LoginHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(body, ct);
                return result.ToHttpResult(response => Results.Ok(response));
            })
            .WithTags("Auth")
            .WithSummary("Sign in")
            .WithDescription("Returns an access token. In Swagger, copy accessToken, press Authorize and paste it.")
            .AllowAnonymous()
            .Produces<LoginResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return app;
    }
}
