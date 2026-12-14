using System.ComponentModel.DataAnnotations;

namespace AnimalShelterMVC.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
        [Phone(ErrorMessage = "Podaj poprawny format numeru telefonu.")]
        [StringLength(20)]
        [Display(Name = "Telefon kontaktowy")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wybierz warunki mieszkaniowe.")]
        [StringLength(50)]
        [Display(Name = "Warunki mieszkaniowe")]
        public string HousingType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzasadnienie jest wymagane.")]
        [StringLength(1000, MinimumLength = 15, ErrorMessage = "Uzasadnienie musi zawierać minimum 15 znaków.")]
        [Display(Name = "Dlaczego chcesz adoptować to zwierzę?")]
        public string Motivation { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "Zgoda na wizytę przedadopcyjną jest wymagana.")]
        [Display(Name = "Wyrażam zgodę na wizytę przedadopcyjną")]
        public bool AgreedToHomeVisit { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Status wniosku")]
        public string Status { get; set; } = "Oczekujący";

        [StringLength(500)]
        [Display(Name = "Notatka pracownika schroniska")]
        public string? AdminNote { get; set; }

        [Display(Name = "Data złożenia")]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Display(Name = "Zwierzę")]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Required]
        [Display(Name = "Wnioskodawca")]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}