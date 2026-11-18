using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Features.Referentiels;
using ImpressionsEcole.Application.Features.Utilisateurs;

namespace ImpressionsEcole.Api.Endpoints;

/// <summary>Écrans d'administration de l'imprimeur : comptes et listes.</summary>
internal static class AdminEndpoints
{
    public sealed record ModifierUtilisateurRequete(string Nom, IReadOnlyList<AffectationDto> Affectations);
    public sealed record ActivationRequete(bool Actif);
    public sealed record NomRequete(string Nom);
    public sealed record NiveauRequete(string Nom, int Ordre);

    public static void MapAdmin(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin").RequireAuthorization("Imprimeur").WithTags("Administration");

        // Comptes
        admin.MapGet("/utilisateurs", (IDispatcher d, CancellationToken ct) => d.Query(new ListerUtilisateurs(), ct));
        admin.MapPost("/utilisateurs", async (CreerUtilisateur cmd, IDispatcher d, CancellationToken ct) =>
        {
            var id = await d.Send(cmd, ct);
            return Results.Created($"/api/admin/utilisateurs/{id}", new { id });
        });
        admin.MapPut("/utilisateurs/{id:guid}", (Guid id, ModifierUtilisateurRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new ModifierUtilisateur(id, r.Nom, r.Affectations), ct));
        admin.MapPost("/utilisateurs/{id:guid}/reinitialiser-pin", (Guid id, IDispatcher d, CancellationToken ct) =>
            d.Send(new ReinitialiserPin(id), ct));
        admin.MapPost("/utilisateurs/{id:guid}/activation", (Guid id, ActivationRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new ChangerActivation(id, r.Actif), ct));

        // Listes : sections → niveaux → classes, et matières
        admin.MapGet("/referentiels", (IDispatcher d, CancellationToken ct) => d.Query(new ListerReferentiels(), ct));
        admin.MapPost("/sections/{sectionId:guid}/niveaux", async (Guid sectionId, NiveauRequete r, IDispatcher d, CancellationToken ct) =>
            new { id = await d.Send(new AjouterNiveau(sectionId, r.Nom, r.Ordre), ct) });
        admin.MapPost("/niveaux/{niveauId:guid}/classes", async (Guid niveauId, NomRequete r, IDispatcher d, CancellationToken ct) =>
            new { id = await d.Send(new AjouterClasse(niveauId, r.Nom), ct) });
        admin.MapPost("/sections/{sectionId:guid}/matieres", async (Guid sectionId, NomRequete r, IDispatcher d, CancellationToken ct) =>
            new { id = await d.Send(new AjouterMatiere(sectionId, r.Nom), ct) });
        admin.MapPost("/classes/{id:guid}/activation", (Guid id, ActivationRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new ChangerActivationReferentiel(TypeReferentiel.Classe, id, r.Actif), ct));
        admin.MapPost("/matieres/{id:guid}/activation", (Guid id, ActivationRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new ChangerActivationReferentiel(TypeReferentiel.Matiere, id, r.Actif), ct));
    }
}
