using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCotisation.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        public string Telephone { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{Prenom} {Nom}";
    }
}