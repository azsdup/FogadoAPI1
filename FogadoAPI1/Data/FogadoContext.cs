using FogadoAPI.Models;
using FogadoAPI1.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace FogadoAPI1.Data
{
    public class FogadoContext : DbContext
    {
        public FogadoContext(DbContextOptions<FogadoContext> options) : base(options) { }

        public DbSet<Szoba> Szobak { get; set; }
        public DbSet<Vendeg> Vendegek { get; set; }
        public DbSet<Foglalas> Foglalasok { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Szoba>(entity =>
            {
                entity.ToTable("szobak");
                entity.HasKey(e => e.Szazon).HasName("pk_szobak");
                entity.Property(e => e.Sznev).HasMaxLength(6).IsRequired();
                entity.Property(e => e.Agy).IsRequired();
                entity.Property(e => e.Potagy).IsRequired();
            });

            modelBuilder.Entity<Vendeg>(entity =>
            {
                entity.ToTable("vendegek");
                entity.HasKey(e => e.Vsorsz).HasName("pk_vendegek");
                entity.Property(e => e.Vnev).HasMaxLength(16).IsRequired();
                entity.Property(e => e.Irsz).IsRequired();
            });

            modelBuilder.Entity<Foglalas>(entity =>
            {
                entity.ToTable("foglalasok");
                entity.HasKey(e => e.Fsorsz).HasName("pk_foglalasok");
                entity.Property(e => e.Erk).IsRequired();
                entity.Property(e => e.Tav).IsRequired();
                entity.Property(e => e.Fo).IsRequired();

                entity.HasOne(f => f.VendegRef)
                      .WithMany(v => v.Foglalasok)
                      .HasForeignKey(f => f.Vendeg)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_foglalas_vendeg");

                entity.HasOne(f => f.SzobaRef)
                      .WithMany(s => s.Foglalasok)
                      .HasForeignKey(f => f.Szoba)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_foglalas_szoba");
            });
        }
    }
}
