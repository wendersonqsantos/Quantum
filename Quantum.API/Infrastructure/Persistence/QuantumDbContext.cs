
using Quantum.API.Domain.Administracao;
using Microsoft.EntityFrameworkCore;

namespace Quantum.API.Infrastructure.Persistence;

public class QuantumDbContext : DbContext
{
    public QuantumDbContext(
        DbContextOptions<QuantumDbContext> options)
        : base(options)
    {
    }

    // Entidades do módulo Administração
    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<PerfilAcesso> PerfisAcesso { get; set; }

    public DbSet<Permissao> Permissoes { get; set; }

    public DbSet<UsuarioPerfil> UsuariosPerfis { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da entidade UsuarioPerfil
        modelBuilder.Entity<UsuarioPerfil>(entity =>
        {
            // Chave primária composta
            entity.HasKey(up => new
            {
                up.UsuarioId,
                up.PerfilAcessoId
            });

            // Relacionamento com Usuario
            entity.HasOne(up => up.Usuario)
                  .WithMany(u => u.UsuariosPerfis)
                  .HasForeignKey(up => up.UsuarioId);

            // Relacionamento com PerfilAcesso
            entity.HasOne(up => up.PerfilAcesso)
                  .WithMany(p => p.UsuariosPerfis)
                  .HasForeignKey(up => up.PerfilAcessoId);
        });
    }
}
