using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Features.Auth;

namespace ImpressionsEcole.Api.Endpoints;

internal static class AuthEndpoints
{
    public static void MapAuth(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/connexion", (Connexion cmd, IDispatcher d, CancellationToken ct) => d.Send(cmd, ct))
           .AllowAnonymous()
           .RequireRateLimiting("connexion")
           .WithTags("Connexion");
    }
}
