using ShopifyIntegration.Core.Providers.Models.Events;
using ShopifyIntegration.Core.Auth;

namespace ShopifyIntegration.Core.Managers
{
    public interface IAccountManager
    {
        WebResponse<string> GetConnectLink(UserTokenDetails userTokenDetails, string subdomain);
        Task ConnectAsync(AccountConnectDto request);
        Task DisconnetAsync(string locationID, UserTokenDetails userTokenDetails);
        Task SaveEventAsync(EventWebhookCallback request, string locationId, string locationID, string tenantID);
    }
}
