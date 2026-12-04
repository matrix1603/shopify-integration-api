using Marten.Events.Daemon;
using ShopifySharp;
using ShopifyIntegration.Core.Providers.Models.Events;

namespace ShopifyIntegration.Core
{
    public static class EventMapper
    {
        public static EventDto MapToEventDto(this EventWebhookCallback entity, AccountEntity? accountDetail, string eventStatus)
        {
            var model = new EventDto
            {
                EventName = "order",
                EventDateUtc = entity.CreatedAt,
                ProviderKey = "shopify",
                EventTypeKey = "order",
                EventStatusKey = eventStatus,
                LocationID = accountDetail.LocationID,
                ProviderEventID = entity.Id.ToString(),
                TenantID = accountDetail.TenantID,
                EventGuests = new List<EventGuestDto>
                {
                    new()
                    {
                        FullName = entity.Customer.FirstName + " "+entity.Customer.LastName,
                        LastName = entity.Customer.LastName,
                        FirstName = entity.Customer.FirstName,
                        Email = entity.Customer.Email,
                        PhoneNumber=entity.Customer.Phone
                    }
                }
            };

            return model;
        }

        public static EventDto MapToEventDto(AccountConnectDto? accountDetail,  Order order ,string eventStatus, DateTime eventDate)
        {
            var model = new EventDto
            {
                EventName = "order",
                EventDateUtc = eventDate,
                ProviderKey = "shopify",
                EventTypeKey = "order",
                EventStatusKey = eventStatus,
                LocationID = accountDetail.LocationID,
                ProviderEventID = order.Id.ToString(),
                TenantID = accountDetail.UserTokenDetails.TenantID,
                EventGuests = new List<EventGuestDto>
                {
                    new()
                    {
                        FullName = order.Customer.FirstName + " "+order.Customer.LastName,
                        LastName = order.Customer.LastName,
                        FirstName = order.Customer.FirstName,
                        Email = order.Customer.Email,
                        PhoneNumber=order.Customer.Phone
                    }
                }
            };

            return model;
        }
    }
}
