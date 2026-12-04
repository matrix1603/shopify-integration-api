namespace ShopifyIntegration.Core;

public class EventDto
{
    // provided in auth token
    public string TenantID { get; set; }
    // provided in controller endpoint
    public string? LocationID { get; set; }
    // provider key eg:'calendly', 'hubspot', 'shopify'
    public string ProviderKey { get; set; }
    // the unique id of the event from the provider
    public string ProviderEventID { get; set; }

    // extracted from provider
    public string EventName { get; set; }
    // event type key examples 'payment', 'meeting'
    public string EventTypeKey { get; set; }
    // mostly used for payments but other events can have it
    // this can be null, example statuses 'open', 'closed', 'paid'
    public string? EventStatusKey { get; set; }
    public DateTimeOffset? EventDateUtc { get; set; }
    public List<EventGuestDto> EventGuests { get; set; }

    public DateTime? EventCreatedDateUtc { get; set; }
    // used for events that have a start and end datetime
    public DateTime? EventStartDateUtc { get; set; }
    public DateTime? EventEndDateUtc { get; set; }
}