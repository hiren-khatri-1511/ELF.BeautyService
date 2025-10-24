using ELF.Beauty.Api.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class AuthenticationFilter : IAuthorizationFilter
{
    private readonly string _apiKey;
    private readonly ILogger<AuthenticationFilter> _logger;

    public AuthenticationFilter(ILogger<AuthenticationFilter> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiKey = Environment.GetEnvironmentVariable(AppConstants.ApiKey) ?? string.Empty;

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException("API key is not configured in app settings.");
        }
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var request = context.HttpContext.Request;

        if (!request.Headers.TryGetValue(AppConstants.ApiKeyHeaderName, out var providedApiKey))
        {
            _logger.LogWarning("API key header missing.");
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!string.Equals(_apiKey, providedApiKey, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid API key provided.");
            context.Result = new UnauthorizedResult();
            return;
        }

        // Authorized - proceed
        _logger.LogDebug("API key validated successfully.");
    }
}
