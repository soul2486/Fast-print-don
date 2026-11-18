using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Utilisateurs;

public sealed class Utilisateur : Entity
{
    private readonly List<Affectation> _affectations = [];

    private Utilisateur() { }
    public Utilisateur(string nom, string telephone, Role role)
    {
        Nom = nom.Trim(); Telephone = telephone.Trim(); Role = role; Actif = true;
    }

    public string Nom { get; private set; } = null!;
    public string Telephone { get; private set; } = null!;
    /// <summary>Vide tant que l'utilisateur n'a pas choisi son PIN.</summary>
    public string? PinHash { get; private set; }
    public Role Role { get; private set; }
    public bool Actif { get; private set; }
    public DateTimeOffset? DerniereConnexion { get; private set; }
    public IReadOnlyCollection<Affectation> Affectations => _affectations;

    public bool PeutToutVoir => Role is Role.Imprimeur or Role.Directeur;

    public void DefinirPin(string pinHash) => PinHash = pinHash;
    public void ReinitialiserPin() => PinHash = null;
    public void Desactiver() => Actif = false;
    public void Reactiver() => Actif = true;
    public void Renommer(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom)) throw new DomainException("Le nom est obligatoire.");
        Nom = nom.Trim();
    }
    public void MarquerConnexion(DateTimeOffset le) => DerniereConnexion = le;

    /// <summary>Les affectations servent à suggérer, jamais à restreindre.</summary>
    public void Affecter(Guid classeId, Guid? matiereId)
    {
        if (_affectations.Any(a => a.ClasseId == classeId && a.MatiereId == matiereId)) return;
        _affectations.Add(new Affectation(Id, classeId, matiereId));
    }

    public void RemplacerAffectations(IEnumerable<(Guid ClasseId, Guid? MatiereId)> affectations)
    {
        _affectations.Clear();
        foreach (var (classeId, matiereId) in affectations.Distinct()) Affecter(classeId, matiereId);
    }
}
