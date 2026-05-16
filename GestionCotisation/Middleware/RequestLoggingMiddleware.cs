using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace GestionCotisation.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString("N")[..8];
            
            // Logger la requête entrante
            var request = context.Request;
            _logger.LogInformation(
                "[{RequestId}] {Method} {Path} | IP: {RemoteIP} | User: {User} | Started",
                requestId,
                request.Method,
                request.Path,
                GetClientIpAddress(context),
                context.User?.Identity?.Name ?? "Anonymous"
            );

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(
                    ex,
                    "[{RequestId}] {Method} {Path} | ERROR | Duration: {ElapsedMs}ms | Status: {StatusCode}",
                    requestId,
                    request.Method,
                    request.Path,
                    stopwatch.ElapsedMilliseconds,
                    context.Response.StatusCode
                );
                throw;
            }

            stopwatch.Stop();

            // Logger la réponse
            var logLevel = GetLogLevel(context.Response.StatusCode);
            _logger.Log(
                logLevel,
                "[{RequestId}] {Method} {Path} | Completed | Duration: {ElapsedMs}ms | Status: {StatusCode}",
                requestId,
                request.Method,
                request.Path,
                stopwatch.ElapsedMilliseconds,
                context.Response.StatusCode
            );

            // Logger les requêtes suspectes
            if (IsSuspiciousRequest(context))
            {
                _logger.LogWarning(
                    "[{RequestId}] SUSPICIOUS_REQUEST: {Method} {Path} | IP: {RemoteIP} | User: {User} | UA: {UserAgent}",
                    requestId,
                    request.Method,
                    request.Path,
                    GetClientIpAddress(context),
                    context.User?.Identity?.Name ?? "Anonymous",
                    request.Headers["User-Agent"].ToString()
                );
            }
        }

        private string GetClientIpAddress(HttpContext context)
        {
            var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xForwardedFor))
            {
                return xForwardedFor.Split(',')[0].Trim();
            }

            var xRealIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xRealIp))
            {
                return xRealIp;
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        private LogLevel GetLogLevel(int statusCode)
        {
            return statusCode switch
            {
                >= 500 => LogLevel.Error,
                >= 400 => LogLevel.Warning,
                >= 300 => LogLevel.Information,
                _ => LogLevel.Debug
            };
        }

        private bool IsSuspiciousRequest(HttpContext context)
        {
            var request = context.Request;
            var path = request.Path.Value?.ToLower() ?? "";
            var userAgent = request.Headers["User-Agent"].ToString().ToLower();

            // Vérifier les patterns suspects
            var suspiciousPatterns = new[]
            {
                "..", "/", "%2e%2e", "%2f", "admin", "config", "web.config",
                ".env", ".git", "phpmyadmin", "wp-admin", "xmlrpc.php"
            };

            var isPathSuspicious = suspiciousPatterns.Any(pattern => 
                path.Contains(pattern) || path.Contains(System.Web.HttpUtility.UrlEncode(pattern)));

            var isUserAgentSuspicious = string.IsNullOrEmpty(userAgent) || 
                userAgent.Contains("bot") || 
                userAgent.Contains("scanner") || 
                userAgent.Contains("crawler");

            return isPathSuspicious || isUserAgentSuspicious;
        }
    }

    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
