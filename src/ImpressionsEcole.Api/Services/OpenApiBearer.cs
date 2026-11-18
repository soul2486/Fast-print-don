using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ImpressionsEcole.Api.Services;

/// <summary>
/// Déclare le jeton JWT dans le document OpenAPI : Scalar affiche alors un champ
/// « Authentication » où coller le jeton reçu de /api/auth/connexion.
/// (API Microsoft.OpenApi 2.x, utilisée par ASP.NET Core 10.)
/// </summary>
internal sealed class OpenApiBearer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument doc, OpenApiDocumentTransformerContext ctx, CancellationToken ct)
    {
        doc.Components ??= new OpenApiComponents();
        doc.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        doc.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Jeton renvoyé par POST /api/auth/connexion"
        };
        doc.Security ??= [];
        doc.Security.Add(new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", doc)] = [] });
        return Task.CompletedTask;
    }
}
