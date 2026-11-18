using ImpressionsEcole.Domain.Demandes;
using ImpressionsEcole.Domain.Referentiels;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NpgsqlTypes;

namespace ImpressionsEcole.Infrastructure.Persistence.Configurations;

internal sealed class DemandeConfiguration : IEntityTypeConfiguration<Demande>
{
    public void Configure(EntityTypeBuilder<Demande> b)
    {
        b.ToTable("Demande");
        b.Property(x => x.Titre).HasMaxLength(150).IsRequired();
        b.Property(x => x.AnneeScolaire).HasMaxLength(9).IsRequired();
        b.Property(x => x.Statut).HasConversion<short>();
        b.Ignore(x => x.TotalCopies);
        b.Ignore(x => x.TotalPagesAImprimer);

        b.HasOne<Utilisateur>().WithMany().HasForeignKey(x => x.AuteurId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Matiere>().WithMany().HasForeignKey(x => x.MatiereId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<TypeDocument>().WithMany().HasForeignKey(x => x.TypeDocumentId).OnDelete(DeleteBehavior.Restrict);

        // Recherche plein texte : colonne générée + index GIN, invisible pour le domaine.
        b.Property<NpgsqlTsVector>("Recherche")
            .HasComputedColumnSql(
                "to_tsvector('french'::regconfig, coalesce(\"Titre\", '') || ' ' || coalesce(\"Note\", ''))",
                stored: true);
        b.HasIndex("Recherche").HasMethod("GIN");
        b.HasIndex(x => new { x.Statut, x.DateLimite });
        b.HasIndex(x => x.AuteurId);

        b.HasMany(x => x.Classes).WithOne().HasForeignKey(x => x.DemandeId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Fichiers).WithOne().HasForeignKey(x => x.DemandeId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Evenements).WithOne().HasForeignKey(x => x.DemandeId).OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Classes).UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Navigation(x => x.Fichiers).UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Navigation(x => x.Evenements).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class DemandeClasseConfiguration : IEntityTypeConfiguration<DemandeClasse>
{
    public void Configure(EntityTypeBuilder<DemandeClasse> b)
    {
        b.ToTable("DemandeClasse", t => t.HasCheckConstraint("CK_DemandeClasse_Copies", "\"NombreCopies\" > 0"));
        b.HasKey(x => new { x.DemandeId, x.ClasseId });
        b.HasOne<Classe>().WithMany().HasForeignKey(x => x.ClasseId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FichierConfiguration : IEntityTypeConfiguration<Fichier>
{
    public void Configure(EntityTypeBuilder<Fichier> b)
    {
        b.ToTable("Fichier");
        b.Property(x => x.Role).HasConversion<short>();
        b.Property(x => x.NomOriginal).HasMaxLength(255).IsRequired();
        b.Property(x => x.TypeMime).HasMaxLength(100).IsRequired();
        b.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsRequired();
        b.Property(x => x.DriveFileId).HasMaxLength(100).IsRequired();
        b.Property(x => x.MiniatureDriveId).HasMaxLength(100);
        b.HasIndex(x => x.Sha256);
        b.HasIndex(x => x.DemandeId);
    }
}

internal sealed class EvenementConfiguration : IEntityTypeConfiguration<Evenement>
{
    public void Configure(EntityTypeBuilder<Evenement> b)
    {
        b.ToTable("Evenement");
        b.Property(x => x.Type).HasConversion<short>();
        b.HasOne<Utilisateur>().WithMany().HasForeignKey(x => x.ParUtilisateurId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.DemandeId, x.Le });
    }
}
