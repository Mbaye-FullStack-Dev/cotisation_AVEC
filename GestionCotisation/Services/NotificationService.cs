using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionCotisation.Data;
using GestionCotisation.Models;

namespace GestionCotisation.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public NotificationService(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task CreateNotificationAsync(string userId, string title, string message, 
            NotificationType type = NotificationType.Info, string? link = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task CreateNotificationForAllUsersAsync(string title, string message, 
            NotificationType type = NotificationType.Info, string? link = null)
        {
            var users = await _userManager.Users.ToListAsync();
            
            foreach (var user in users)
            {
                await CreateNotificationAsync(user.Id, title, message, type, link);
            }
        }

        public async Task CreateNotificationForRoleAsync(string roleName, string title, string message, 
            NotificationType type = NotificationType.Info, string? link = null)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
            
            foreach (var user in usersInRole)
            {
                await CreateNotificationAsync(user.Id, title, message, type, link);
            }
        }

        // Notifications spécifiques pour les paiements
        public async Task NotifyPaymentReceivedAsync(string userId, decimal montant, string memberName)
        {
            await CreateNotificationAsync(
                userId,
                "Paiement reçu",
                $"Un paiement de {montant:N0} FCFA a été enregistré pour {memberName}.",
                NotificationType.Payment,
                "/Paiements"
            );
        }

        public async Task NotifyPaymentReminderAsync(string userId, decimal dette, string memberName)
        {
            await CreateNotificationAsync(
                userId,
                "Rappel de cotisation",
                $"Vous avez une dette de {dette:N0} FCFA pour {memberName}. Veuillez régler votre cotisation.",
                NotificationType.Debt,
                "/MemberDashboard"
            );
        }

        public async Task NotifyDebtClearedAsync(string userId, string memberName)
        {
            await CreateNotificationAsync(
                userId,
                "Cotisation réglée",
                $"Félicitations ! La cotisation de {memberName} est maintenant à jour.",
                NotificationType.Success,
                "/MemberDashboard"
            );
        }

        // Notifications système
        public async Task NotifySystemUpdateAsync(string message)
        {
            await CreateNotificationForAllUsersAsync(
                "Mise à jour système",
                message,
                NotificationType.System
            );
        }

        public async Task NotifyWelcomeAsync(string userId, string userName)
        {
            await CreateNotificationAsync(
                userId,
                "Bienvenue !",
                $"Bonjour {userName}, bienvenue dans le système de gestion des cotisations. Votre compte a été créé avec succès.",
                NotificationType.Success,
                "/MemberDashboard"
            );
        }

        // Notifications pour les administrateurs
        public async Task NotifyNewMemberAsync(string memberName)
        {
            await CreateNotificationForRoleAsync(
                "Admin",
                "Nouveau membre",
                $"Un nouveau membre ({memberName}) s'est inscrit dans le système.",
                NotificationType.Info,
                "/Members"
            );
        }

        public async Task NotifyNewPaymentAsync(decimal montant, string memberName)
        {
            await CreateNotificationForRoleAsync(
                "Admin",
                "Nouveau paiement",
                $"Un paiement de {montant:N0} FCFA a été enregistré pour {memberName}.",
                NotificationType.Payment,
                "/Paiements"
            );
        }
    }
}
