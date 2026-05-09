using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Models;

namespace MeuCrud.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<DetalheProduto> DetalhesProduto { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalheProduto>()
                .HasOne(d => d.Produto)
                .WithOne(p => p.DetalheProduto)
                .HasForeignKey<DetalheProduto>(d => d.ProdutoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalheProduto>()
                .HasIndex(d => d.ProdutoId)
                .IsUnique();
        }
    }
}
