using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;

namespace PeloPicoData.Persistencia.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Farm> Farms { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<FarmVisit> FarmVisits { get; set; }
        public DbSet<ClinicAppointment> ClinicAppointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<ClinicTreatment> ClinicTreatments { get; set; }
        public DbSet<PetVaccine> PetVaccines { get; set; }
        public DbSet<SanitationCampaign> SanitationCampaigns { get; set; }
        public DbSet<FarmTreatment> FarmTreatments { get; set; }
        public DbSet<PositiveAnimal> PositiveAnimals { get; set; }
        public DbSet<FarmAnimal> FarmAnimals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FarmVisit>()
                .HasOne(f => f.Veterinarian)
                .WithMany(u => u.FarmVisits)
                .HasForeignKey(f => f.VeterinarianId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(m => m.Veterinarian)
                .WithMany(u => u.MedicalRecords)
                .HasForeignKey(m => m.VeterinarianId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FarmTreatment>()
                    .HasOne(ft => ft.Visit)      
                    .WithMany(v => v.FarmTreatments)
                    .HasForeignKey(ft => ft.VisitId)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FarmTreatment>()
                .HasOne(ft => ft.Animal)    
                .WithMany()
                .HasForeignKey(ft => ft.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PositiveAnimal>()
                .HasOne(pa => pa.SanitationCampaign)
                .WithMany(sc => sc.PositiveAnimals)
                .HasForeignKey(pa => pa.SanitationCampaignId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PositiveAnimal>()
                .HasOne(pa => pa.Animal)     
                .WithMany()
                .HasForeignKey(pa => pa.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}