using ShopifySharp;
using ShopifySharp.Lists;

namespace ShopifyIntegration.Core
{
    public interface IShopifyProvider
    {
        Task<AccessTokenResponse> GetTokenAsync(string code, string subDomain);
        Task<AccessTokenResponse> RefreshAccessTokenAsync(string refreshToken, string authCode);
        Task RevokeAccessTokenAsync(string token);

        Task<Webhook> CreateOrderFulfieldWebhookAsync(string token, string callback);
        Task<Webhook> CreateOrderPaidWebhookAsync(string token, string callback);
        Task<string> DeleteWebhookSubscriptionAsync(string token, string uuid, long id);
        
        Task<ListResult<Order>?> GetOrdersListAsync(string token);
        string GetConnectLink(string subdomain);
    }
}
