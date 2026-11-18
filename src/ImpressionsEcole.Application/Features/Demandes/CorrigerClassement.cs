using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Demandes;

public sealed record CorrigerClassement(Guid DemandeId, Guid MatiereId, Guid TypeDocumentId, IReadOnlyList<ClasseCopies> Classes)
    : ICommand<bool>;

internal sealed class CorrigerClassementHandler(IAppDbContext db, ICurrentUser me, IClock clock)
    : ICommandHandler<CorrigerClassement, bool>
{
    public async Task<bool> Handle(CorrigerClassement cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);

        var demande = await db.Demandes.Include(d => d.Classes).Include(d => d.Evenements)
            .FirstOrDefaultAsync(d => d.Id == cmd.DemandeId, ct)
            ?? throw new NotFoundException("Demande introuvable.");

        demande.CorrigerClassement(cmd.MatiereId, cmd.TypeDocumentId,
            cmd.Classes.Select(c => (c.ClasseId, c.Copies)).ToList(), me.Id, clock.Maintenant);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
