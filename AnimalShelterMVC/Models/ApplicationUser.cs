using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AnimalShelterMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(50)]
        [Display(Name = "Imię")]
        public string? FirstName { get; set; }

        [StringLength(50)]
        [Display(Name = "Nazwisko")]
        public string? LastName { get; set; }

        [StringLength(100)]
        [Display(Name = "Miasto")]
        public string? City { get; set; }

        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}