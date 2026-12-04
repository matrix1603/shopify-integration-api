using Newtonsoft.Json;
using System.Text.Json.Serialization;
using ShopifySharp;

namespace ShopifyIntegration.Core.Providers.Models.Events
{
    public class EventWebhookCallback
    {
            [JsonPropertyName("id")]
            public long? Id { get; set; }

            [JsonPropertyName("app_id")]
            public long? AppId { get; set; }

            [JsonPropertyName("cancelled_at")]
            public DateTimeOffset? CancelledAt { get; set; }

            [JsonPropertyName("closed_at")]
            public DateTimeOffset? ClosedAt { get; set; }

            [JsonPropertyName("created_at")]
            public DateTimeOffset? CreatedAt { get; set; }

            [JsonPropertyName("order_number")]
            public int? OrderNumber { get; set; }

            [JsonPropertyName("customer")]
            public Customer Customer { get; set; }

            [JsonPropertyName("user_id")]
            public long? UserId { get; set; }
    }
}
