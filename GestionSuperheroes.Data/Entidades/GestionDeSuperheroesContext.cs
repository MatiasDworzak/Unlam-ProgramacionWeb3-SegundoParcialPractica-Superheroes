using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionSuperheroes.Web.Entidades;

public partial class GestionDeSuperheroesContext : DbContext
{
    public GestionDeSuperheroesContext()
    {
    }

    public GestionDeSuperheroesContext(DbContextOptions<GestionDeSuperheroesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Superheroe> Superheroes { get; set; }

    public virtual DbSet<Universo> Universos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server =DESKTOP-AEPEPKG\\SQLEXPRESS; Database=GestionDeSuperheroes; Trusted_Connection= True; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Superheroe>(entity =>
        {
            entity.HasKey(e => e.IdSuperheroe).HasName("PK__Superher__11BA23C98F7171FD");

            entity.ToTable("Superheroe");

            entity.Property(e => e.NombreSuperheroe).HasMaxLength(50);

            entity.HasOne(d => d.IdUniversoNavigation).WithMany(p => p.Superheroes)
                .HasForeignKey(d => d.IdUniverso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Superhero__IdUni__4BAC3F29");
        });

        modelBuilder.Entity<Universo>(entity =>
        {
            entity.HasKey(e => e.IdUniverso).HasName("PK__Universo__B30809416E1B0B7E");

            entity.ToTable("Universo");

            entity.Property(e => e.NombreUniverso).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
