using System.ComponentModel.DataAnnotations;

namespace AnimalShelterMVC.Models
{
    public class Shelter
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa placówki jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków.")]
        [Display(Name = "Nazwa placówki")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Miasto jest wymagane.")]
        [StringLength(80)]
        [Display(Name = "Miasto")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres jest wymagany.")]
        [StringLength(150)]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
        [Phone(ErrorMessage = "Podaj poprawny numer telefonu.")]
        [StringLength(20)]
        [Display(Name = "Telefon kontaktowy")]
        public string PhoneNumber { get; set; } = string.Empty;

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}