using Microsoft.EntityFrameworkCore;
using G_cabinetMedical.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace G_cabinetMedical.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        // DbSet properties for each entity in your model
        public DbSet<Patient> Patients { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<TransactionFinanciere> TransactionFinancieres { get; set; }
        public DbSet<DossierMedical> DossierMedicals { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        // Constructor accepting DbContextOptions
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Additional configuration if needed
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Ensure base IdentityDbContext configuration is applied


            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.RendezVous)
                .HasForeignKey(r => r.PatientId);
            modelBuilder.Entity<TransactionFinanciere>()
                .HasOne(t => t.Patient)
                .WithMany(p => p.TransactionFinancieres)
                .HasForeignKey(t => t.PatientId);
            modelBuilder.Entity<DossierMedical>()
                .HasOne(d => d.Patient)
                .WithMany(p => p.DossierMedicals)
                .HasForeignKey(d => d.PatientId);
        }
    }
}
