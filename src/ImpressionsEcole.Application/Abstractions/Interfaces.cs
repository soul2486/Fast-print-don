using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Demandes;
using ImpressionsEcole.Domain.Referentiels;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Section> Sections { get; }
    DbSet<Niveau> Niveaux { get; }
    DbSet<Classe> Classes { get; }
    DbSet<Matiere> Matieres { get; }
    DbSet<TypeDocument> TypesDocument { get; }
    DbSet<Utilisateur> Utilisateurs { get; }
    DbSet<Demande> Demandes { get; }
    DbSet<Fichier> Fichiers { get; }
    DbSet<Evenement> Evenements { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface ICurrentUser
{
    Guid Id { get; }
    Role Role { get; }
    bool EstConnecte { get; }
}

public interface IClock
{
    DateTimeOffset Maintenant { get; }
}

public interface IPinHasher
{
    string Hacher(string pin);
    bool Verifier(string pin, string hash);
}

public interface ITokenService
{
    string Creer(Utilisateur utilisateur);
}

/// <summary>Crée une session d'envoi Google Drive : le téléphone envoie ensuite le fichier directement.</summary>
public interface IStockageFichiers
{
    Task<string> CreerSessionEnvoi(string nom, string typeMime, long taille, string origine, CancellationToken ct);
    string LienConsultation(string driveFileId);
}

public sealed record DoublonTrouve(Guid DemandeId, string Titre, StatutDemande Statut, DateTimeOffset CreeeLe, bool Exact, int Distance);

public interface IDoublonFinder
{
    Task<IReadOnlyList<DoublonTrouve>> Chercher(string sha256, long? dHash, int seuil, CancellationToken ct);
}

public interface IRechercheDemandes
{
    /// <summary>Filtre plein texte (titre + note), en français.</summary>
    IQueryable<Demande> Filtrer(IQueryable<Demande> source, string texte);
}
