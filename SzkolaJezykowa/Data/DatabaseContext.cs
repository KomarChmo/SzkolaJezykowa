using Microsoft.EntityFrameworkCore;
using SzkolaJezykowa.Models;
using System.IO;

namespace SzkolaJezykowa.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Kursant> Kursanci { get; set; }
        public DbSet<Lektor> Lektorzy { get; set; }
        public DbSet<Kurs> Kursy { get; set; }
        public DbSet<Grupa> Grupy { get; set; }
        public DbSet<Semestr> Semestry { get; set; }
        public DbSet<Zapis> Zapisy { get; set; }
        public DbSet<Platnosc> Platnosci { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string dbPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "szkola_jezykowa.db");

                optionsBuilder.UseSqlite(
                    $"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kurs>()
                .HasKey(k => k.IdKursu);

            modelBuilder.Entity<Semestr>()
                .HasKey(s => s.IdSemestru);

            modelBuilder.Entity<Grupa>()
                .HasKey(g => g.IdGrupy);

            modelBuilder.Entity<Zapis>()
                .HasKey(z => z.IdZapisu);

            modelBuilder.Entity<Platnosc>()
                .HasKey(p => p.IdPlatnosci);

            modelBuilder.Entity<Kurs>()
                .Property(k => k.CenaSemestru)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Platnosc>()
                .Property(p => p.Kwota)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Grupa>()
                .HasOne<Kurs>()
                .WithMany()
                .HasForeignKey(g => g.IdKursu)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Grupa>()
                .HasOne<Lektor>()
                .WithMany()
                .HasForeignKey(g => g.IdLektora)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Grupa>()
                .HasOne<Semestr>()
                .WithMany()
                .HasForeignKey(g => g.IdSemestru)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Zapis>()
                .HasOne<Kursant>()
                .WithMany()
                .HasForeignKey(z => z.IdKursanta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Zapis>()
                .HasOne<Grupa>()
                .WithMany()
                .HasForeignKey(z => z.IdGrupy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Zapis>()
                .HasIndex(z => new { z.IdKursanta, z.IdGrupy })
                .IsUnique();

            modelBuilder.Entity<Platnosc>()
                .HasOne<Kursant>()
                .WithMany()
                .HasForeignKey(p => p.IdKursanta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Platnosc>()
                .HasOne<Semestr>()
                .WithMany()
                .HasForeignKey(p => p.IdSemestru)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
