//Nama : Chris Maruli Siagian
//NIM : 2481004
//Nama : Nico Fajar Raja Nainggolan
//NIM : 2481023
//Mata Kuliah: Pemrograman Framework .NET

using Microsoft.EntityFrameworkCore;
using KosMbakMerry.Models;

namespace KosMbakMerry.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Kamar> Kamar { get; set; }
        public DbSet<Penghuni> Penghuni { get; set; }
        public DbSet<Pembayaran> Pembayaran { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kamar>()
            .Property(k => k.NomorKamar)
            .HasMaxLength(10);

            modelBuilder.Entity<Kamar>()
            .Property(k => k.Status)
            .HasMaxLength(10);

            modelBuilder.Entity<Kamar>()
            .HasIndex(k => k.NomorKamar)
            .IsUnique();

            modelBuilder.Entity<Penghuni>()
            .Property(p => p.Nama)
            .HasMaxLength(100);

            modelBuilder.Entity<Penghuni>()
            .Property(p => p.NoHp)
            .HasMaxLength(20);

            modelBuilder.Entity<Penghuni>()
            .HasOne(p => p.Kamar)
            .WithMany()
            .HasForeignKey(p => p.KamarId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pembayaran>()
            .Property(p => p.Periode)
            .HasMaxLength(7);

            modelBuilder.Entity<Pembayaran>()
            .HasOne(p => p.Penghuni)
            .WithMany()
            .HasForeignKey(p => p.PenghuniId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}