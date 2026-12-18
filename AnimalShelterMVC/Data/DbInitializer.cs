using AnimalShelterMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimalShelterMVC.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Automatyczne zastosowanie migracji 
            await context.Database.MigrateAsync();

            // 1. Role
            string[] roles = ["Admin", "User"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Konta testowe
            await EnsureUserAsync(
                userManager,
                email: "admin@lapadodomu.pl",
                password: "Admin123!",
                firstName: "Anna",
                lastName: "Nowak",
                city: "Kraków",
                role: "Admin");

            var regularUser = await EnsureUserAsync(
                userManager,
                email: "user@lapadodomu.pl",
                password: "User123!",
                firstName: "Jan",
                lastName: "Kowalski",
                city: "Kraków",
                role: "User");

            // 3. Gatunki
            if (!await context.Species.AnyAsync())
            {
                var speciesList = new List<Species>
                {
                    new()
                    {
                        Name = "Pies",
                        CareRequirements = "Codzienne spacery (min. 2–3 razy dziennie), zbilansowana karma, regularne szczepienia i dużo kontaktu z opiekunem."
                    },
                    new()
                    {
                        Name = "Kot",
                        CareRequirements = "Czysta kuweta, drapak, stały dostęp do świeżej wody, karma wysokomięsna oraz bezpieczne, zabezpieczone okna."
                    },
                    new()
                    {
                        Name = "Królik",
                        CareRequirements = "Stały dostęp do siana i wody, przestronny wybieg lub klatka, delikatna obsługa i regularna kontrola uzębienia."
                    }
                };

                context.Species.AddRange(speciesList);
                await context.SaveChangesAsync();
            }

            // 4. Placówki schroniska
            if (!await context.Shelters.AnyAsync())
            {
                var shelters = new List<Shelter>
                {
                    new()
                    {
                        Name = "Schronisko ŁapaDoDomu – Centrum",
                        City = "Kraków",
                        Address = "ul. Rybna 12",
                        PhoneNumber = "+48 12 345 67 89"
                    },
                    new()
                    {
                        Name = "Azyl ŁapaDoDomu – Północ",
                        City = "Warszawa",
                        Address = "ul. Leśna 45",
                        PhoneNumber = "+48 22 987 65 43"
                    }
                };

                context.Shelters.AddRange(shelters);
                await context.SaveChangesAsync();
            }

            // 5. Przykładowe zwierzęta
            if (!await context.Animals.AnyAsync())
            {
                var dog = await context.Species.FirstAsync(s => s.Name == "Pies");
                var cat = await context.Species.FirstAsync(s => s.Name == "Kot");
                var rabbit = await context.Species.FirstAsync(s => s.Name == "Królik");

                var krakow = await context.Shelters.FirstAsync(s => s.City == "Kraków");
                var warszawa = await context.Shelters.FirstAsync(s => s.City == "Warszawa");

                var animals = new List<Animal>
                {
                    new()
                    {
                        Name = "Burek",
                        AgeInYears = 4,
                        Gender = "Samiec",
                        Description = "Energiczny i bardzo przyjacielski kundelek. Ładnie chodzi na smyczy i uwielbia aportować.",
                        IsAvailable = true,
                        SpeciesId = dog.Id,
                        ShelterId = krakow.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-20)
                    },
                    new()
                    {
                        Name = "Luna",
                        AgeInYears = 2,
                        Gender = "Samica",
                        Description = "Łagodna suczka, świetnie odnajduje się w mieszkaniu i bardzo lubi towarzystwo dzieci.",
                        IsAvailable = true,
                        SpeciesId = dog.Id,
                        ShelterId = warszawa.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-14)
                    },
                    new()
                    {
                        Name = "Mruczek",
                        AgeInYears = 3,
                        Gender = "Samiec",
                        Description = "Spokojny kot domowy, korzysta z kuwety i chętnie spędza popołudnia na kolanach.",
                        IsAvailable = true,
                        SpeciesId = cat.Id,
                        ShelterId = krakow.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-10)
                    },
                    new()
                    {
                        Name = "Klara",
                        AgeInYears = 1,
                        Gender = "Samica",
                        Description = "Ciekawska, młoda kotka pełna energii. Szuka domu, w którym będzie miała drapak i dużo zabawy.",
                        IsAvailable = true,
                        SpeciesId = cat.Id,
                        ShelterId = warszawa.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-7)
                    },
                    new()
                    {
                        Name = "Kasia",
                        AgeInYears = 2,
                        Gender = "Samica",
                        Description = "Cicha i oswojona króliczka miniaturka. Uwielbia świeżą zieleninę i spokojne otoczenie.",
                        IsAvailable = true,
                        SpeciesId = rabbit.Id,
                        ShelterId = krakow.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new()
                    {
                        Name = "Max",
                        AgeInYears = 7,
                        Gender = "Samiec",
                        Description = "Starszy, wierny owczarek niemiecki – obecnie zarezerwowany i w trakcie procedury adopcyjnej.",
                        IsAvailable = false,
                        SpeciesId = dog.Id,
                        ShelterId = warszawa.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-30)
                    }
                };

                context.Animals.AddRange(animals);
                await context.SaveChangesAsync();
            }

            // 6. Przykładowy wniosek adopcyjny (aby wszystkie 5 tabel miało dane)
            if (!await context.AdoptionRequests.AnyAsync())
            {
                var sampleAnimal = await context.Animals.FirstOrDefaultAsync(a => a.Name == "Mruczek");
                if (sampleAnimal != null)
                {
                    context.AdoptionRequests.Add(new AdoptionRequest
                    {
                        PhoneNumber = "+48 500 600 700",
                        HousingType = "Mieszkanie",
                        Motivation = "Szukam spokojnego towarzysza do mieszkania, mam zabezpieczony balkon i doświadczenie z kotami.",
                        AgreedToHomeVisit = true,
                        Status = "Oczekujący",
                        AnimalId = sampleAnimal.Id,
                        UserId = regularUser.Id,
                        SubmittedAt = DateTime.UtcNow.AddDays(-2)
                    });
                    await context.SaveChangesAsync();
                }
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string firstName,
            string lastName,
            string city,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName,
                    City = city
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Nie udało się utworzyć użytkownika {email}: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }
    }
}