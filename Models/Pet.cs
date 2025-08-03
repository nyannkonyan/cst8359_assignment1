using assignment1.Models;
using System.ComponentModel.DataAnnotations;

namespace assignment1.Models
{
    public class Pet
    {
        public int Id { get; set; } 

        public string MicrochipId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the pet's name")]
        public string Name { get; set; } = string.Empty;

        public string Species { get; set; } = string.Empty;

        
        [Display(Name = "Vet Doctor")]
        public int VetDoctorId { get; set; }
        public VetDoctor? VetDoctor { get; set; }

        
        public PetProfile? PetProfile { get; set; }
    }
}
