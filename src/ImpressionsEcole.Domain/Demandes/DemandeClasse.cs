using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Demandes;

/// <summary>Table de liaison Demande ↔ Classe, avec le nombre de copies pour cette classe.</summary>
public sealed class DemandeClasse
{
    private DemandeClasse() { }
    internal DemandeClasse(Guid demandeId, Guid classeId, int nombreCopies)
    {
        if (nombreCopies <= 0) throw new DomainException("Le nombre de copies doit être supérieur à 0.");
        DemandeId = demandeId; ClasseId = classeId; NombreCopies = nombreCopies;
    }

    public Guid DemandeId { get; private set; }
    public Guid ClasseId { get; private set; }
    public int NombreCopies { get; private set; }

    internal void ModifierCopies(int nombreCopies)
    {
        if (nombreCopies <= 0) throw new DomainException("Le nombre de copies doit être supérieur à 0.");
        NombreCopies = nombreCopies;
    }
}
