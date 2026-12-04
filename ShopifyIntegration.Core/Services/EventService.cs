using Microsoft.Extensions.Configuration;
using ShopifyIntegration.Core;

namespace ShopifyIntegration.Core.Services;

public class EventService : IEventService
{
    private readonly IConfiguration _configuration;
    private Dictionary<string, string> _headers;
    private string _automationAPIBaseUrl;

    public EventService(IAccountRepository accountRepository, IConfiguration configuration)
    {
        _configuration = configuration;
        var authorization = this._configuration["Settings:AutomationAPI:Authorization"];
        _headers = new Dictionary<string, string> { { "Authorization", authorization } };
        _automationAPIBaseUrl = this._configuration["Settings:AutomationAPI:BaseUrl"];
    }

    public async Task<bool> Save(EventDto eventDto)
    {
        var response = await ApiHelperService.
        PostAsync<WebResponse<bool>>($"{_automationAPIBaseUrl}/event/save", eventDto, _headers);

        return response == null ? false : response.Success;
    }

    public async Task<bool> SaveList(List<EventDto> eventDtos)
    {
        var response = await ApiHelperService.
           PostAsync<WebResponse<bool>>($"{_automationAPIBaseUrl}/event/save-list", eventDtos, _headers);

        return response == null ? false : response.Success;
    }

    public async Task<bool> Delete(string providerEventID)
    {
        var response = await ApiHelperService.
           DeleteAsync<WebResponse<bool>>($"{_automationAPIBaseUrl}/event/delete/{providerEventID}", _headers);

        return response == null ? false : response.Success;
    }

    public async Task<bool> DeleteList(string tenantID, string locationID)
    {
        var response = await ApiHelperService.
           DeleteAsync<WebResponse<bool>>($"{_automationAPIBaseUrl}/event/delete-list/{tenantID}/{locationID}", _headers);

        return response == null ? false : response.Success;
    }
}
