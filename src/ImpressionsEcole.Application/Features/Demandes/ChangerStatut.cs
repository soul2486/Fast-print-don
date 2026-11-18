using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

public sealed record ChangerStatut(Guid DemandeId, StatutDemande Statut) : ICommand<bool>;

internal sealed class ChangerStatutHandler(IAppDbContext db, ICurrentUser me, IClock clock)
    : ICommandHandler<ChangerStatut, bool>
{
    public async Task<bool> Handle(ChangerStatut cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);

        var demande = await db.Demandes.Include(d => d.Evenements)
            .FirstOrDefaultAsync(d => d.Id == cmd.DemandeId, ct)
            ?? throw new NotFoundException("Demande introuvable.");

        demande.ChangerStatut(cmd.Statut, me.Id, clock.Maintenant);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
