using Microsoft.Extensions.Configuration;
using ShopifyIntegration.Core;

namespace ShopifyIntegration.Core.Services;

public interface ILoggerService
{
    Task<bool> LogMessage(LogMessageParams request);
    Task<bool> LogErrors(LogErrorParams request);
    Task<WebResponse<T>> LogErrors<T>(string endoint, Exception ex);
}

public class LoggerService : ILoggerService
{
    private readonly IConfiguration _configuration;
    private Dictionary<string, string> _loggerHeaders;
    private string _logErrorsUrl;
    private string _logMessageUrl;

    public LoggerService(IConfiguration configuration)
    {
        this._configuration = configuration;
        this._logErrorsUrl = this._configuration["Logger:LogErrorsUrl"];
        this._logMessageUrl = this._configuration["Logger:LogMessageUrl"];
        var loggerAuthorization = this._configuration["Logger:Authorization"];
        this._loggerHeaders = new Dictionary<string, string> { { "Authorization", loggerAuthorization } };
    }

    public async Task<bool> LogMessage(LogMessageParams request)
    {
        var result = await ApiHelperService.PostAsync<bool>(_logMessageUrl, request, _loggerHeaders);
        return result;
    }

    public async Task<bool> LogErrors(LogErrorParams request)
    {
        var result = await ApiHelperService.PostAsync<bool>(_logErrorsUrl, request, _loggerHeaders);
        return result;
    }

    public async Task<WebResponse<T>> LogErrors<T>(string endoint, Exception ex)
    {
        if (!IsLocalhost(endoint))
        {
            var requestBody = new LogErrorParams()
            {
                ApiName = GetSubdomain(endoint),
                Endpoint = endoint,
                ErrorMessage = ex.Message,
                InnerException = ex.InnerException?.Message ?? string.Empty
            };
            var result = await ApiHelperService.PostAsync<bool>(_logErrorsUrl, requestBody, _loggerHeaders);
        }

        var message = $"Message: {ex.Message} {Environment.NewLine} InnerException: {ex.InnerException?.Message}";
        return new WebResponse<T>
        {
            Success = false,
            Message = message
        };
    }

    #region Private Methods

    private string GetSubdomain(string link)
    {
        Uri uri = new Uri(link);
        string host = uri.Host;

        // split the host name by the '.' character
        string[] hostParts = host.Split('.');

        // get the subdomain (if any)
        string subdomain = "";
        if (hostParts.Length > 2)
        {
            subdomain = hostParts[0];
        }

        return subdomain;
    }

    private bool IsLocalhost(string link)
    {
        Uri uri = new Uri(link);
        string domain = uri.Host;
        return domain.StartsWith("localhost");
    }

    #endregion
}