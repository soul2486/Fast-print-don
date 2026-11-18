using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Demandes;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

/// <summary>L'imprimeur joint sa version retravaillée (PDF, Publisher…), liée à l'original.</summary>
public sealed record AjouterMiseEnPage(Guid DemandeId, NouveauFichier Fichier) : ICommand<bool>;

internal sealed class AjouterMiseEnPageHandler(IAppDbContext db, ICurrentUser me, IClock clock)
    : ICommandHandler<AjouterMiseEnPage, bool>
{
    public async Task<bool> Handle(AjouterMiseEnPage cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        var demande = await db.Demandes.Include(d => d.Fichiers).Include(d => d.Evenements)
            .FirstOrDefaultAsync(d => d.Id == cmd.DemandeId, ct)
            ?? throw new NotFoundException("Demande introuvable.");

        demande.AjouterMiseEnPage(cmd.Fichier, me.Id, clock.Maintenant);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
