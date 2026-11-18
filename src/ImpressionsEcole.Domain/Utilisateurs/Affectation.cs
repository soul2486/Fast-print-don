namespace ImpressionsEcole.Domain.Utilisateurs;

/// <summary>Lien enseignant ↔ classe (↔ matière). Vide côté matière = toutes.</summary>
public sealed class Affectation
{
    private Affectation() { }
    internal Affectation(Guid utilisateurId, Guid classeId, Guid? matiereId)
    {
        UtilisateurId = utilisateurId; ClasseId = classeId; MatiereId = matiereId;
    }

    public Guid UtilisateurId { get; private set; }
    public Guid ClasseId { get; private set; }
    public Guid? MatiereId { get; private set; }
}
