using Microsoft.AspNetCore.Identity;

namespace GestionCotisation.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Nom { get; set; }
        public string? Prenom { get; set; }
        public int? MemberId { get; set; }
        public Member? Member { get; set; }
    }
}
