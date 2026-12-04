using ShopifyIntegration.Core;
using ShopifyIntegration.Core.Auth;

namespace ShopifyIntegration.Core.Services;

public interface IAccountService
{
    Task<WebResponse<bool>> IsConnectedAsync(string locationID, UserTokenDetails userTokenDetails);
    Task<WebResponse<bool>> ConnectAsync(AccountConnectDto accountConnectDto);
    Task<WebResponse<bool>> DisConnectAsync(string locationID, UserTokenDetails userTokenDetails);
    Task<AccountEntity?> Detail(string locationID, string tenantID);
    Task<WebResponse<bool>> UpdateRefreshTokenAsync(string locationId, string tenantId, string refreshToken);
}