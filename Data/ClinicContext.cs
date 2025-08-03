using Microsoft.EntityFrameworkCore;
using assignment1.Models;
namespace assignment1.Data
{
    public class ClinicContext : DbContext
    {
        public ClinicContext(DbContextOptions<ClinicContext> options) : base(options) { }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.PetProfile)
                .WithOne(pp => pp.Pet)
                .HasForeignKey<PetProfile>(pp => pp.PetId);
        }
    }
}
