using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace GestionCotisation.Services
{
    public class AuditService
    {
        private readonly ILogger<AuditService> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public AuditService(ILogger<AuditService> logger, UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public async Task LogActionAsync(ClaimsPrincipal user, string action, string details = null, string ipAddress = null)
        {
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = user?.Identity?.Name;

            var logMessage = $"AUDIT: User {userName} (ID: {userId}) performed action: {action}";
            
            if (!string.IsNullOrEmpty(details))
            {
                logMessage += $" | Details: {details}";
            }
            
            if (!string.IsNullOrEmpty(ipAddress))
            {
                logMessage += $" | IP: {ipAddress}";
            }

            _logger.LogInformation(logMessage);

            // Vous pourriez aussi sauvegarder dans une table d'audit de la base de données
            // await SaveAuditToDatabase(userId, action, details, ipAddress);
        }

        public void LogSecurityEvent(string eventType, string details, string ipAddress = null)
        {
            var logMessage = $"SECURITY: {eventType} | {details}";
            
            if (!string.IsNullOrEmpty(ipAddress))
            {
                logMessage += $" | IP: {ipAddress}";
            }

            _logger.LogWarning(logMessage);
        }

        public void LogError(string error, string details = null, string userId = null)
        {
            var logMessage = $"ERROR: {error}";
            
            if (!string.IsNullOrEmpty(details))
            {
                logMessage += $" | Details: {details}";
            }
            
            if (!string.IsNullOrEmpty(userId))
            {
                logMessage += $" | User: {userId}";
            }

            _logger.LogError(logMessage);
        }

        public async Task LogLoginAttemptAsync(ClaimsPrincipal user, bool success, string ipAddress = null)
        {
            var userName = user?.Identity?.Name ?? "Unknown";
            var action = success ? "LOGIN_SUCCESS" : "LOGIN_FAILED";
            
            await LogActionAsync(user, action, $"Login attempt for user {userName}", ipAddress);
        }

        public async Task LogDataAccessAsync(ClaimsPrincipal user, string resource, string operation, string details = null)
        {
            await LogActionAsync(user, $"DATA_ACCESS_{operation.ToUpper()}", $"Resource: {resource} | {details}");
        }

        public async Task LogConfigurationChangeAsync(ClaimsPrincipal user, string configuration, string oldValue, string newValue)
        {
            await LogActionAsync(user, "CONFIG_CHANGE", 
                $"Config: {configuration} | From: {oldValue} | To: {newValue}");
        }
    }

    public static class AuditEvents
    {
        public const string LOGIN_SUCCESS = "LOGIN_SUCCESS";
        public const string LOGIN_FAILED = "LOGIN_FAILED";
        public const string LOGOUT = "LOGOUT";
        public const string PASSWORD_CHANGE = "PASSWORD_CHANGE";
        public const string ROLE_ASSIGNMENT = "ROLE_ASSIGNMENT";
        public const string DATA_ACCESS = "DATA_ACCESS";
        public const string CONFIG_CHANGE = "CONFIG_CHANGE";
        public const string SECURITY_VIOLATION = "SECURITY_VIOLATION";
        public const string SUSPICIOUS_ACTIVITY = "SUSPICIOUS_ACTIVITY";
    }
}
