using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Demandes;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

public sealed record ClasseCopies(Guid ClasseId, int Copies);

public sealed record CreerDemande(
    string Titre, string? Note, DateOnly? DateLimite, Guid MatiereId, Guid TypeDocumentId,
    IReadOnlyList<ClasseCopies> Classes, IReadOnlyList<NouveauFichier> Fichiers) : ICommand<Guid>;

internal sealed class CreerDemandeHandler(IAppDbContext db, ICurrentUser me, IClock clock)
    : ICommandHandler<CreerDemande, Guid>
{
    public async Task<Guid> Handle(CreerDemande cmd, CancellationToken ct)
    {
        // Toute classe active est autorisée : le profil suggère, il ne limite pas.
        var ids = cmd.Classes.Select(c => c.ClasseId).Distinct().ToList();
        var nbActives = await db.Classes.CountAsync(c => ids.Contains(c.Id) && c.Active, ct);
        if (nbActives != ids.Count) throw new DomainException("Une des classes choisies n'existe pas ou n'est plus active.");
        if (!await db.Matieres.AnyAsync(m => m.Id == cmd.MatiereId && m.Active, ct))
            throw new DomainException("Matière inconnue.");
        if (!await db.TypesDocument.AnyAsync(t => t.Id == cmd.TypeDocumentId, ct))
            throw new DomainException("Type de document inconnu.");

        var demande = Demande.Creer(
            me.Id, cmd.MatiereId, cmd.TypeDocumentId, cmd.Titre, cmd.Note, cmd.DateLimite,
            cmd.Classes.Select(c => (c.ClasseId, c.Copies)).ToList(), cmd.Fichiers, clock.Maintenant);

        db.Demandes.Add(demande);
        await db.SaveChangesAsync(ct);
        return demande.Id;
    }
}
