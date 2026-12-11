using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RapidWiki.Domain.Entities;

namespace RapidWiki.Infrastructure.Persistence;

internal sealed class MapaMentalConfiguration : IEntityTypeConfiguration<MapaMental>
{
    public void Configure(EntityTypeBuilder<MapaMental> mapa)
    {
        mapa.Property(m => m.Titulo).HasMaxLength(200);
        mapa.Property(m => m.Descricao).HasMaxLength(2000);
        mapa.Property(m => m.ConteudoPublicado).HasColumnType("longtext");
        mapa.Property(m => m.Versao).IsConcurrencyToken();
        mapa.HasIndex(m => new { m.PublicadoEm, m.Id });
        mapa.HasOne(m => m.Autor).WithMany().HasForeignKey(m => m.AutorId).OnDelete(DeleteBehavior.Restrict);

        mapa.HasOne(m => m.Rascunho).WithOne()
            .HasForeignKey<MapaMentalRascunho>(r => r.MapaMentalId).OnDelete(DeleteBehavior.Cascade);

        mapa.HasMany(m => m.Departamentos).WithMany().UsingEntity<Dictionary<string, object>>(
            "MapaMentalDepartamentos",
            j => j.HasOne<Departamento>().WithMany().HasForeignKey("DepartamentoId").OnDelete(DeleteBehavior.Restrict),
            j => j.HasOne<MapaMental>().WithMany().HasForeignKey("MapaMentalId").OnDelete(DeleteBehavior.Cascade));
    }
}

internal sealed class MapaMentalRascunhoConfiguration : IEntityTypeConfiguration<MapaMentalRascunho>
{
    public void Configure(EntityTypeBuilder<MapaMentalRascunho> rascunho)
    {
        rascunho.HasKey(r => r.MapaMentalId);
        rascunho.HasIndex(r => r.Id).IsUnique();
        rascunho.HasIndex(r => new { r.AtualizadoEm, r.MapaMentalId });
        rascunho.Property(r => r.Titulo).HasMaxLength(200);
        rascunho.Property(r => r.Descricao).HasMaxLength(2000);
        rascunho.Property(r => r.Conteudo).HasColumnType("longtext");
        rascunho.HasOne<Usuario>().WithMany().HasForeignKey(r => r.EditorId).OnDelete(DeleteBehavior.Restrict);

        rascunho.HasMany(r => r.Departamentos).WithMany().UsingEntity<Dictionary<string, object>>(
            "MapaMentalRascunhoDepartamentos",
            j => j.HasOne<Departamento>().WithMany().HasForeignKey("DepartamentoId").OnDelete(DeleteBehavior.Restrict),
            j => j.HasOne<MapaMentalRascunho>().WithMany().HasForeignKey("MapaMentalId").OnDelete(DeleteBehavior.Cascade));
    }
}
