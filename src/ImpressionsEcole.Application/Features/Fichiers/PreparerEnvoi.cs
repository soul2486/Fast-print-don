using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Application.Features.Fichiers;

/// <summary>Renvoie l'URL d'envoi Google Drive : le fichier ne transite pas par l'API.</summary>
public sealed record PreparerEnvoi(string Nom, string TypeMime, long Taille, string Origine) : ICommand<string>;

internal sealed class PreparerEnvoiHandler(IStockageFichiers stockage) : ICommandHandler<PreparerEnvoi, string>
{
    private const long TailleMax = 25 * 1024 * 1024;

    public Task<string> Handle(PreparerEnvoi cmd, CancellationToken ct)
    {
        if (cmd.Taille is <= 0 or > TailleMax) throw new DomainException("Fichier vide ou trop lourd (25 Mo maximum).");
        return stockage.CreerSessionEnvoi(cmd.Nom, cmd.TypeMime, cmd.Taille, cmd.Origine, ct);
    }
}
