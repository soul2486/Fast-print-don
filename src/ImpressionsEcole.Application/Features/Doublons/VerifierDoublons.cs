using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;

namespace ImpressionsEcole.Application.Features.Doublons;

/// <summary>Appelée par le téléphone AVANT l'envoi, avec les empreintes calculées localement.</summary>
public sealed record VerifierDoublons(string Sha256, long? DHash) : IQuery<IReadOnlyList<DoublonTrouve>>;

internal sealed class VerifierDoublonsHandler(IDoublonFinder finder)
    : IQueryHandler<VerifierDoublons, IReadOnlyList<DoublonTrouve>>
{
    /// <summary>Bits différents tolérés sur 64 ; à régler après les premiers tests.</summary>
    private const int Seuil = 6;

    public Task<IReadOnlyList<DoublonTrouve>> Handle(VerifierDoublons q, CancellationToken ct) =>
        finder.Chercher(q.Sha256.ToLowerInvariant(), q.DHash, Seuil, ct);
}
