using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

public sealed record ClasseDetail(Guid ClasseId, string Nom, int Copies);
public sealed record FichierDetail(Guid Id, RoleFichier Role, string NomOriginal, string TypeMime, long Taille, int NbPages,
    string DriveFileId, string? MiniatureDriveId, string Lien, DateTimeOffset AjouteLe);
public sealed record EvenementDetail(TypeEvenement Type, string? AncienneValeur, string? NouvelleValeur, string Par, DateTimeOffset Le);

public sealed record DemandeDetailDto(
    Guid Id, string Titre, string? Note, Guid AuteurId, string Auteur, Guid MatiereId, string Matiere,
    Guid TypeDocumentId, string Type, StatutDemande Statut, DateOnly? DateLimite, string AnneeScolaire, short Trimestre,
    DateTimeOffset CreeeLe, IReadOnlyList<ClasseDetail> Classes, IReadOnlyList<FichierDetail> Fichiers,
    IReadOnlyList<EvenementDetail> Historique, int TotalCopies, int TotalPagesAImprimer);

/// <summary>
/// Détail d'une demande. Quand l'imprimeur l'ouvre et qu'elle est « Envoyé », elle passe à « Vu » :
/// l'enseignant sait ainsi que sa demande a été prise en compte.
/// </summary>
public sealed record OuvrirDemande(Guid Id) : ICommand<DemandeDetailDto>;

internal sealed class OuvrirDemandeHandler(IAppDbContext db, ICurrentUser me, IClock clock, IStockageFichiers stockage)
    : ICommandHandler<OuvrirDemande, DemandeDetailDto>
{
    public async Task<DemandeDetailDto> Handle(OuvrirDemande cmd, CancellationToken ct)
    {
        var d = await db.Demandes
            .Include(x => x.Classes).Include(x => x.Fichiers).Include(x => x.Evenements)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == cmd.Id, ct)
            ?? throw new NotFoundException("Demande introuvable.");

        // Même message qu'une demande inexistante : on ne révèle pas l'existence des demandes des autres.
        if (me.Role == Role.Enseignant && d.AuteurId != me.Id) throw new NotFoundException("Demande introuvable.");

        if (me.Role == Role.Imprimeur && d.Statut == StatutDemande.Envoye)
        {
            d.MarquerVue(me.Id, clock.Maintenant);
            await db.SaveChangesAsync(ct);
        }

        var classeIds = d.Classes.Select(c => c.ClasseId).ToList();
        var nomsClasses = await db.Classes.Where(c => classeIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Nom, ct);
        var userIds = d.Evenements.Select(e => e.ParUtilisateurId).Append(d.AuteurId).Distinct().ToList();
        var noms = await db.Utilisateurs.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Nom, ct);
        var matiere = await db.Matieres.Where(m => m.Id == d.MatiereId).Select(m => m.Nom).FirstAsync(ct);
        var type = await db.TypesDocument.Where(t => t.Id == d.TypeDocumentId).Select(t => t.Nom).FirstAsync(ct);

        return new DemandeDetailDto(
            d.Id, d.Titre, d.Note, d.AuteurId, noms.GetValueOrDefault(d.AuteurId, "?"), d.MatiereId, matiere,
            d.TypeDocumentId, type, d.Statut, d.DateLimite, d.AnneeScolaire, d.Trimestre, d.CreeeLe,
            d.Classes.Select(c => new ClasseDetail(c.ClasseId, nomsClasses.GetValueOrDefault(c.ClasseId, "?"), c.NombreCopies)).ToList(),
            d.Fichiers.OrderBy(f => f.AjouteLe).Select(f => new FichierDetail(f.Id, f.Role, f.NomOriginal, f.TypeMime, f.Taille,
                f.NbPages, f.DriveFileId, f.MiniatureDriveId, stockage.LienConsultation(f.DriveFileId), f.AjouteLe)).ToList(),
            d.Evenements.OrderBy(e => e.Le).Select(e => new EvenementDetail(e.Type, e.AncienneValeur, e.NouvelleValeur,
                noms.GetValueOrDefault(e.ParUtilisateurId, "?"), e.Le)).ToList(),
            d.TotalCopies, d.TotalPagesAImprimer);
    }
}
