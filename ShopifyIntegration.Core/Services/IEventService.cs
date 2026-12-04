using ShopifyIntegration.Core;

namespace ShopifyIntegration.Core.Services;

public interface IEventService
{
    Task<bool> Save(EventDto eventDto);
    Task<bool> SaveList(List<EventDto> eventDtos);

    Task<bool> Delete(string providerEventID);
    Task<bool> DeleteList(string tenantID, string locationID);
}