using System;
using System.ComponentModel.DataAnnotations;

namespace GestionCotisation.Models
{
    public class Paiement
    {
        public int Id { get; set; }

        [Required]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; }

        [Required]
        public int MemberId { get; set; }
        public Member? Member { get; set; }
    }
}