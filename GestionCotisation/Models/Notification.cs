using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GestionCotisation.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public string? Link { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }

        // Types de notifications
        public NotificationType Type { get; set; } = NotificationType.Info;

        // Navigation properties
        public virtual IdentityUser User { get; set; } = null!;
    }

    public enum NotificationType
    {
        Info,
        Success,
        Warning,
        Error,
        Payment,
        Debt,
        System
    }
}
