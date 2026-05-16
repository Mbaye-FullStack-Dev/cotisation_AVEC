using System;
using System.ComponentModel.DataAnnotations;

namespace GestionCotisation.Models
{
    public class Cotisation
    {
        public int Id { get; set; }
        [Required]
        public decimal Montant { get; set; }

        public DateTime DateEcheance { get; set; }

        [Required]
        public int MemberId { get; set; }  // 🔗 lien avec membre
        public Member? Member { get; set; }
    }
}