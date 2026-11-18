using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ImpressionsEcole.Api.Services;

/// <summary>Transforme les exceptions connues en réponses ProblemDetails lisibles par la PWA.</summary>
internal sealed class GestionErreurs(ILogger<GestionErreurs> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (code, titre) = ex switch
        {
            DomainException => (StatusCodes.Status400BadRequest, ex.Message),
            BadHttpRequestException b => (b.StatusCode, "Requête invalide."),
            NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message),
            UnauthorizedException or UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Connexion requise ou refusée."),
            _ => (StatusCodes.Status500InternalServerError, "Erreur inattendue, réessayez.")
        };
        if (code == 500) logger.LogError(ex, "Erreur non gérée");

        http.Response.StatusCode = code;
        await http.Response.WriteAsJsonAsync(new ProblemDetails { Status = code, Title = titre }, ct);
        return true;
    }
}
