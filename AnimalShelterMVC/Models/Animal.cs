using System.ComponentModel.DataAnnotations;

namespace AnimalShelterMVC.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię zwierzęcia jest wymagane.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Imię musi mieć od 2 do 60 znaków.")]
        [Display(Name = "Imię")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj wiek zwierzęcia.")]
        [Range(0, 30, ErrorMessage = "Wiek musi mieścić się w przedziale 0–30 lat.")]
        [Display(Name = "Wiek (lata)")]
        public int AgeInYears { get; set; }

        [Required(ErrorMessage = "Płeć zwierzęcia jest wymagana.")]
        [StringLength(20)]
        [Display(Name = "Płeć")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis zwierzęcia jest wymagany.")]
        [StringLength(1000, ErrorMessage = "Opis może mieć maksymalnie 1000 znaków.")]
        [Display(Name = "Opis i charakter")]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Adres URL zdjęcia")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Dostępny do adopcji")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Data dodania")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Wybierz gatunek.")]
        [Display(Name = "Gatunek")]
        public int SpeciesId { get; set; }
        public Species? Species { get; set; }

        [Required(ErrorMessage = "Wybierz placówkę.")]
        [Display(Name = "Placówka")]
        public int ShelterId { get; set; }
        public Shelter? Shelter { get; set; }

        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}