using ImpressionsEcole.Domain.Referentiels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImpressionsEcole.Infrastructure.Persistence.Configurations;

internal sealed class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> b)
    {
        b.ToTable("Section");
        b.Property(x => x.Nom).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Nom).IsUnique();
    }
}

internal sealed class NiveauConfiguration : IEntityTypeConfiguration<Niveau>
{
    public void Configure(EntityTypeBuilder<Niveau> b)
    {
        b.ToTable("Niveau");
        b.Property(x => x.Nom).HasMaxLength(50).IsRequired();
        b.HasOne<Section>().WithMany().HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.SectionId, x.Nom }).IsUnique();
    }
}

internal sealed class ClasseConfiguration : IEntityTypeConfiguration<Classe>
{
    public void Configure(EntityTypeBuilder<Classe> b)
    {
        b.ToTable("Classe");
        b.Property(x => x.Nom).HasMaxLength(50).IsRequired();
        b.Property(x => x.AnneeScolaire).HasMaxLength(9).IsRequired();
        b.HasOne<Niveau>().WithMany().HasForeignKey(x => x.NiveauId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.NiveauId, x.Nom, x.AnneeScolaire }).IsUnique();
    }
}

internal sealed class MatiereConfiguration : IEntityTypeConfiguration<Matiere>
{
    public void Configure(EntityTypeBuilder<Matiere> b)
    {
        b.ToTable("Matiere");
        b.Property(x => x.Nom).HasMaxLength(80).IsRequired();
        b.HasOne<Section>().WithMany().HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.SectionId, x.Nom }).IsUnique();
    }
}

internal sealed class TypeDocumentConfiguration : IEntityTypeConfiguration<TypeDocument>
{
    public void Configure(EntityTypeBuilder<TypeDocument> b)
    {
        b.ToTable("TypeDocument");
        b.Property(x => x.Nom).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Nom).IsUnique();
    }
}
