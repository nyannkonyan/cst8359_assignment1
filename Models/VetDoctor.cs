using assignment1.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace assignment1.Models
{
    public class VetDoctor
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Please enter the doctor's name")]
        public string Name { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

      
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
