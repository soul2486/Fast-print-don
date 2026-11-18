using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Referentiels;

public sealed class Section : Entity
{
    private Section() { }
    public Section(string nom, int ordre) { Nom = nom.Trim(); Ordre = ordre; }

    public string Nom { get; private set; } = null!;
    public int Ordre { get; private set; }
}
