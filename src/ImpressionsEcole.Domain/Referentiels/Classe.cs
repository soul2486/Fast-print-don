using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Referentiels;

/// <summary>Une salle pour une année scolaire, ex. « CE1 » ou « CE1 B ».</summary>
public sealed class Classe : Entity
{
    private Classe() { }
    public Classe(Guid niveauId, string nom, string anneeScolaire)
    {
        NiveauId = niveauId; Nom = nom.Trim(); AnneeScolaire = anneeScolaire; Active = true;
    }

    public Guid NiveauId { get; private set; }
    public string Nom { get; private set; } = null!;
    public string AnneeScolaire { get; private set; } = null!;
    public bool Active { get; private set; }

    public void Desactiver() => Active = false;
    public void Reactiver() => Active = true;
}
