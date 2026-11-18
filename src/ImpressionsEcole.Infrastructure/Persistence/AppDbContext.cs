using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Demandes;
using ImpressionsEcole.Domain.Referentiels;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Niveau> Niveaux => Set<Niveau>();
    public DbSet<Classe> Classes => Set<Classe>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<TypeDocument> TypesDocument => Set<TypeDocument>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Demande> Demandes => Set<Demande>();
    public DbSet<Fichier> Fichiers => Set<Fichier>();
    public DbSet<Evenement> Evenements => Set<Evenement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Les Id sont générés par le domaine (Guid v7) : EF ne doit pas les considérer comme
        // générés par la base, sinon un enfant ajouté à un agrégat chargé serait pris pour un UPDATE.
        foreach (var type in b.Model.GetEntityTypes().Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)).ToList())
            b.Entity(type.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
    }
}
