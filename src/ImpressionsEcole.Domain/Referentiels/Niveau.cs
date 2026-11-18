using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Referentiels;

public sealed class Niveau : Entity
{
    private Niveau() { }
    public Niveau(Guid sectionId, string nom, int ordre) { SectionId = sectionId; Nom = nom.Trim(); Ordre = ordre; }

    public Guid SectionId { get; private set; }
    public string Nom { get; private set; } = null!;
    public int Ordre { get; private set; }
}
