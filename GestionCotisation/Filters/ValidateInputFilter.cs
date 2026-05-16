using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.RegularExpressions;

namespace GestionCotisation.Filters
{
    public class ValidateInputFilter : IActionFilter
    {
        private static readonly Regex[] DangerousPatterns = new Regex[]
        {
            // SQL Injection patterns
            new Regex(@"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|UNION)\b)", RegexOptions.IgnoreCase),
            // XSS patterns
            new Regex(@"<script[^>]*>.*?</script>", RegexOptions.IgnoreCase | RegexOptions.Singleline),
            new Regex(@"javascript:", RegexOptions.IgnoreCase),
            new Regex(@"on\w+\s*=", RegexOptions.IgnoreCase),
            // Path traversal
            new Regex(@"\.\.[\\/]", RegexOptions.IgnoreCase),
        };

        public void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var parameter in context.ActionArguments.Values)
            {
                if (parameter != null)
                {
                    var stringValue = parameter.ToString();
                    if (!string.IsNullOrEmpty(stringValue))
                    {
                        foreach (var pattern in DangerousPatterns)
                        {
                            if (pattern.IsMatch(stringValue))
                            {
                                context.Result = new BadRequestObjectResult(new 
                                { 
                                    error = "Entrée invalide détectée", 
                                    message = "Les caractères dangereux ne sont pas autorisés" 
                                });
                                return;
                            }
                        }
                    }
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Pas d'action après exécution
        }
    }

    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(context.ModelState);
            }
        }
    }
}
