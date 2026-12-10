using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RapidWiki.Domain.Entities;

namespace RapidWiki.Infrastructure.Persistence;

public class RapidWikiDbContext : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
{
    public RapidWikiDbContext(DbContextOptions<RapidWikiDbContext> options) : base(options)
    {
    }

    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<DepartamentoFavorito> DepartamentosFavoritos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Procedimento> Procedimentos { get; set; }
    public DbSet<ProcedimentoRascunho> ProcedimentosRascunhos { get; set; }
    public DbSet<Arquivo> Arquivos { get; set; }

    public DbSet<MapaMental> MapasMentais { get; set; }
    public DbSet<MapaMentalRascunho> MapasMentaisRascunhos { get; set; }

    public DbSet<MapaMentalOperacao> MapasMentaisOperacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new MapaMentalConfiguration());
        modelBuilder.ApplyConfiguration(new MapaMentalRascunhoConfiguration());
        modelBuilder.Entity<MapaMentalOperacao>(operacao =>
        {
            operacao.HasKey(o => new { o.MapaMentalId, o.RevisaoId, o.Id });
            operacao.Property(o => o.Assinatura).HasMaxLength(64);
            operacao.HasIndex(o => new { o.MapaMentalId, o.RevisaoId, o.Versao }).IsUnique();
            operacao.HasOne<MapaMental>().WithMany().HasForeignKey(o => o.MapaMentalId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Departamento>()
            .HasIndex(d => d.Nome)
            .IsUnique();

        modelBuilder.Entity<DepartamentoFavorito>(favorito =>
        {
            favorito.HasKey(f => new { f.UsuarioId, f.DepartamentoId });

            favorito.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            favorito.HasOne<Departamento>()
                .WithMany()
                .HasForeignKey(f => f.DepartamentoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Usuario <-> Departamento
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Departamentos)
            .WithMany(d => d.Usuarios)
            .UsingEntity(j => j.ToTable("UsuarioDepartamentos"));


        // Procedimento <-> Departamento
        modelBuilder.Entity<Procedimento>()
            .HasMany(p => p.Departamentos)
            .WithMany(d => d.Procedimentos)
            .UsingEntity(j => j.ToTable("ProcedimentoDepartamentos"));


        // Procedimento -> Autor (Usuario)
        modelBuilder.Entity<Procedimento>()
            .HasOne(p => p.Autor)
            .WithMany(u => u.Procedimentos)
            .HasForeignKey(p => p.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Arquivo <-> Departamento
        modelBuilder.Entity<Arquivo>()
            .HasMany(a => a.Departamentos)
            .WithMany(d => d.Arquivos)
            .UsingEntity(j => j.ToTable("ArquivosDepartamentos"));
    }
}
