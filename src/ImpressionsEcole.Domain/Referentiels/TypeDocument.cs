using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Referentiels;

public sealed class TypeDocument : Entity
{
    private TypeDocument() { }
    public TypeDocument(string nom) { Nom = nom.Trim(); }

    public string Nom { get; private set; } = null!;
}
