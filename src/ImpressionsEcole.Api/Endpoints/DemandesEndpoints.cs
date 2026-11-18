using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Features.Demandes;
using ImpressionsEcole.Application.Features.Doublons;
using ImpressionsEcole.Application.Features.Fichiers;
using ImpressionsEcole.Application.Features.Referentiels;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Demandes;

namespace ImpressionsEcole.Api.Endpoints;

internal static class DemandesEndpoints
{
    public sealed record SessionEnvoiRequete(string Nom, string TypeMime, long Taille);
    public sealed record StatutRequete(StatutDemande Statut);
    public sealed record ClassementRequete(Guid MatiereId, Guid TypeDocumentId, IReadOnlyList<ClasseCopies> Classes);

    public static void MapDemandes(this IEndpointRouteBuilder app, string origineFront)
    {
        var api = app.MapGroup("/api").RequireAuthorization().WithTags("Demandes");

        // Choix du formulaire : toutes les classes, celles de l'enseignant en tête.
        api.MapGet("/referentiels/choix", (IDispatcher d, CancellationToken ct) => d.Query(new ChoixClassement(), ct));

        // 1. Le téléphone vérifie les doublons avec ses empreintes, avant de dépenser de la data.
        api.MapPost("/doublons/verifier", (VerifierDoublons q, IDispatcher d, CancellationToken ct) => d.Query(q, ct));

        // 2. Il obtient une URL d'envoi Drive et y envoie le fichier directement.
        api.MapPost("/fichiers/session", async (SessionEnvoiRequete r, IDispatcher d, CancellationToken ct) =>
            new { url = await d.Send(new PreparerEnvoi(r.Nom, r.TypeMime, r.Taille, origineFront), ct) });

        // 3. Il enregistre la demande avec les identifiants Drive des fichiers.
        api.MapPost("/demandes", async (CreerDemande cmd, IDispatcher d, CancellationToken ct) =>
        {
            var id = await d.Send(cmd, ct);
            return Results.Created($"/api/demandes/{id}", new { id });
        });

        api.MapGet("/demandes", (
            StatutDemande? statut, Guid? classeId, Guid? matiereId, string? texte, int? page,
            IDispatcher d, CancellationToken ct) =>
            d.Query(new ListerDemandes(statut, classeId, matiereId, texte, page ?? 1), ct));

        // Détail + historique ; passe la demande à « Vu » quand l'imprimeur l'ouvre.
        api.MapGet("/demandes/{id:guid}", (Guid id, IDispatcher d, CancellationToken ct) => d.Send(new OuvrirDemande(id), ct));

        api.MapPost("/demandes/{id:guid}/mise-en-page", (Guid id, NouveauFichier f, IDispatcher d, CancellationToken ct) =>
            d.Send(new AjouterMiseEnPage(id, f), ct))
           .RequireAuthorization("Imprimeur");

        api.MapPost("/demandes/{id:guid}/statut", (Guid id, StatutRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new ChangerStatut(id, r.Statut), ct))
           .RequireAuthorization("Imprimeur");

        api.MapPut("/demandes/{id:guid}/classement", (Guid id, ClassementRequete r, IDispatcher d, CancellationToken ct) =>
            d.Send(new CorrigerClassement(id, r.MatiereId, r.TypeDocumentId, r.Classes), ct))
           .RequireAuthorization("Imprimeur");
    }
}
