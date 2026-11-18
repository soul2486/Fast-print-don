using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Application.Common;

internal static class Garde
{
    public static void Imprimeur(ICurrentUser me)
    {
        if (me.Role != Role.Imprimeur) throw new ForbiddenException("Réservé à l'imprimeur.");
    }
}
