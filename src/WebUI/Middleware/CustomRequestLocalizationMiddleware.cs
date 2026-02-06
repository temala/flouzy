
using System.Globalization;
using Duende.IdentityServer.Extensions;
using Microsoft.Extensions.Options;
namespace ERP.WebUI.Middleware;
public class CustomRequestLocalizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IOptions<RequestLocalizationOptions> options;

    public CustomRequestLocalizationMiddleware(RequestDelegate next, IOptions<RequestLocalizationOptions> options)
    {
        _next = next;
        this.options = options;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        var userLanguage = context.Request.Headers["Accept-Language"]!.ToString();

        if (!string.IsNullOrWhiteSpace(userLanguage) && !options.Value.SupportedCultures.IsNullOrEmpty() && options.Value.SupportedCultures!.Any(culture => culture.Name == userLanguage))
        {
            var culture = new CultureInfo(userLanguage);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        await _next(context);
    }
}
