using ImpressionsEcole.Domain.Referentiels;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImpressionsEcole.Infrastructure.Persistence.Configurations;

internal sealed class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> b)
    {
        b.ToTable("Utilisateur");
        b.Property(x => x.Nom).HasMaxLength(120).IsRequired();
        b.Property(x => x.Telephone).HasMaxLength(20).IsRequired();
        b.HasIndex(x => x.Telephone).IsUnique();
        b.Property(x => x.PinHash).HasMaxLength(200);
        b.Property(x => x.Role).HasConversion<short>();
        b.Ignore(x => x.PeutToutVoir);

        b.OwnsMany(x => x.Affectations, a =>
        {
            a.ToTable("Affectation");
            a.WithOwner().HasForeignKey(x => x.UtilisateurId);
            a.Property<int>("Ligne").ValueGeneratedOnAdd();   // clé technique : MatiereId peut être vide
            a.HasKey("Ligne");
            a.HasIndex(x => new { x.UtilisateurId, x.ClasseId, x.MatiereId }).IsUnique().AreNullsDistinct(false);
            a.HasOne<Classe>().WithMany().HasForeignKey(x => x.ClasseId).OnDelete(DeleteBehavior.Cascade);
            a.HasOne<Matiere>().WithMany().HasForeignKey(x => x.MatiereId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Navigation(x => x.Affectations).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
