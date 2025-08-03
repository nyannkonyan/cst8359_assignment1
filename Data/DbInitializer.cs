using assignment1.Models;
namespace assignment1.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ClinicContext context)
        {
            
            context.Database.EnsureCreated();

            
            if (context.VetDoctors.Any())
            {
                return;
            }

            
            var doctors = new VetDoctor[]
            {
                new VetDoctor { Name = "Dr. Smith", Specialty = "Cats" },
                new VetDoctor { Name = "Dr. Johnson", Specialty = "Dogs" },
                new VetDoctor { Name = "Dr. Brown", Specialty = "Birds" }
            };
            context.VetDoctors.AddRange(doctors);
            context.SaveChanges();

            
            var pets = new Pet[]
            {
                new Pet { Name = "Milo", Species = "Cat", VetDoctorId = 1, MicrochipId = "MC001" },
                new Pet { Name = "Buddy", Species = "Dog", VetDoctorId = 2, MicrochipId = "MC002" },
                new Pet { Name = "Coco", Species = "Bird", VetDoctorId = 3, MicrochipId = "MC003" },
                new Pet { Name = "Luna", Species = "Cat", VetDoctorId = 1, MicrochipId = "MC004" }
            };
            context.Pets.AddRange(pets);
            context.SaveChanges();

           
            var profiles = pets.Select(p => new PetProfile
            {
                PetId = p.Id,
                VetNotes = $"Initial notes for {p.Name}"
            }).ToArray();
            context.PetProfiles.AddRange(profiles);
            context.SaveChanges();
        }
    }
}
