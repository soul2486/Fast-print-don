using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

/// <summary>
/// Boîte de réception (imprimeur, directeur) ou historique personnel (enseignant).
/// Sans filtre de statut, l'imprimeur voit « à faire » : tout sauf Imprimé et Archivé.
/// </summary>
public sealed record ListerDemandes(
    StatutDemande? Statut = null, Guid? ClasseId = null, Guid? MatiereId = null, string? Texte = null,
    int Page = 1, int Taille = 30) : IQuery<IReadOnlyList<DemandeResume>>;

public sealed record DemandeResume(
    Guid Id, string Titre, string Auteur, string Matiere, string Type, StatutDemande Statut,
    DateOnly? DateLimite, DateTimeOffset CreeeLe, IReadOnlyList<string> Classes, int TotalCopies, string? MiniatureDriveId);

internal sealed class ListerDemandesHandler(IAppDbContext db, ICurrentUser me, IRechercheDemandes recherche)
    : IQueryHandler<ListerDemandes, IReadOnlyList<DemandeResume>>
{
    public async Task<IReadOnlyList<DemandeResume>> Handle(ListerDemandes q, CancellationToken ct)
    {
        var demandes = db.Demandes.AsNoTracking();

        if (me.Role == Role.Enseignant) demandes = demandes.Where(d => d.AuteurId == me.Id);
        if (q.Statut is { } s) demandes = demandes.Where(d => d.Statut == s);
        else if (me.Role != Role.Enseignant)
            demandes = demandes.Where(d => d.Statut != StatutDemande.Imprime && d.Statut != StatutDemande.Archive);
        if (q.ClasseId is { } c) demandes = demandes.Where(d => d.Classes.Any(x => x.ClasseId == c));
        if (q.MatiereId is { } m) demandes = demandes.Where(d => d.MatiereId == m);
        if (!string.IsNullOrWhiteSpace(q.Texte)) demandes = recherche.Filtrer(demandes, q.Texte);

        var taille = Math.Clamp(q.Taille, 1, 100);
        var page = Math.Max(q.Page, 1);

        return await (
            from d in demandes
            join u in db.Utilisateurs on d.AuteurId equals u.Id
            join mat in db.Matieres on d.MatiereId equals mat.Id
            join t in db.TypesDocument on d.TypeDocumentId equals t.Id
            orderby d.DateLimite == null, d.DateLimite, d.CreeeLe descending
            select new DemandeResume(
                d.Id, d.Titre, u.Nom, mat.Nom, t.Nom, d.Statut, d.DateLimite, d.CreeeLe,
                d.Classes.Join(db.Classes, dc => dc.ClasseId, cl => cl.Id, (dc, cl) => cl.Nom).ToList(),
                d.Classes.Sum(x => x.NombreCopies),
                d.Fichiers.OrderBy(f => f.AjouteLe).Select(f => f.MiniatureDriveId).FirstOrDefault()))
            .Skip((page - 1) * taille).Take(taille)
            .ToListAsync(ct);
    }
}
