using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Demandes;

/// <summary>Historique immuable d'une demande, visible par son auteur.</summary>
public sealed class Evenement : Entity
{
    private Evenement() { }
    internal Evenement(Guid demandeId, TypeEvenement type, string? ancienne, string? nouvelle, Guid par, DateTimeOffset le)
    {
        DemandeId = demandeId; Type = type; AncienneValeur = ancienne; NouvelleValeur = nouvelle;
        ParUtilisateurId = par; Le = le;
    }

    public Guid DemandeId { get; private set; }
    public TypeEvenement Type { get; private set; }
    public string? AncienneValeur { get; private set; }
    public string? NouvelleValeur { get; private set; }
    public Guid ParUtilisateurId { get; private set; }
    public DateTimeOffset Le { get; private set; }
}
