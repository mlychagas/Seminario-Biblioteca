using BibliotecaFacil.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFacil.Data;

public class BibliotecaContext(DbContextOptions<BibliotecaContext> options) : DbContext(options)
{
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Leitor> Leitores => Set<Leitor>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>(entity =>
        {
            entity.ToTable("Livros");
            entity.HasIndex(l => l.ISBN).IsUnique();
        });

        modelBuilder.Entity<Leitor>(entity =>
        {
            entity.ToTable("Leitores");
            entity.HasIndex(l => l.CPF).IsUnique();
        });

        modelBuilder.Entity<Emprestimo>(entity =>
        {
            entity.ToTable("Emprestimos");

            entity.HasOne(e => e.Livro)
                .WithMany(l => l.Emprestimos)
                .HasForeignKey(e => e.LivroId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Leitor)
                .WithMany(l => l.Emprestimos)
                .HasForeignKey(e => e.LeitorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
