using System.ComponentModel.DataAnnotations;

namespace AnimalShelterMVC.Models
{
    public class Species
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa gatunku jest wymagana.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 50 znaków.")]
        [Display(Name = "Nazwa gatunku")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis wymagań opiekuńczych jest wymagany.")]
        [StringLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
        [Display(Name = "Wymagania opiekuńcze")]
        public string CareRequirements { get; set; } = string.Empty;

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}