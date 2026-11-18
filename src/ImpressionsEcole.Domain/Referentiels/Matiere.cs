using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Referentiels;

public sealed class Matiere : Entity
{
    private Matiere() { }
    public Matiere(Guid sectionId, string nom) { SectionId = sectionId; Nom = nom.Trim(); Active = true; }

    public Guid SectionId { get; private set; }
    public string Nom { get; private set; } = null!;
    public bool Active { get; private set; }

    public void Desactiver() => Active = false;
    public void Reactiver() => Active = true;
}
