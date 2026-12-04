using Microsoft.Extensions.Options;
using ShopifyIntegration.Core.Providers.Models.Events;
using ShopifyIntegration.Core.Auth;
using ShopifyIntegration.Core.Services;

namespace ShopifyIntegration.Core.Managers
{
    public class AccountManager : IAccountManager
    {
        private readonly IShopifyProvider _shopifyProvider;
        private readonly IEventService _eventService;
        private readonly IAccountService _accountService;
        private readonly ApplicationSettings _applicationSettings;

        public AccountManager(IShopifyProvider shopifyProvider,
            IEventService eventService,
            IAccountService accountService,
            IOptions<ApplicationSettings> applicationSettingsConfiguration)
        {
            _shopifyProvider = shopifyProvider;
            _eventService = eventService;
            _accountService = accountService;
            _applicationSettings = applicationSettingsConfiguration.Value;
        }

        public WebResponse<string> GetConnectLink(UserTokenDetails userTokenDetails ,string sabdomain)
        {
            var connectLink = _shopifyProvider.GetConnectLink(sabdomain);

            return new WebResponse<string>
            {
                Success = true,
                Data = connectLink
            };
        }

        public async Task ConnectAsync(AccountConnectDto request)
        {
            var result = await _accountService.IsConnectedAsync(request.LocationID, request.UserTokenDetails);

            var account = await _accountService.Detail(request.LocationID, request.UserTokenDetails.TenantID);

            var tokenResponse = await _shopifyProvider.GetTokenAsync(request.AuthCode, request.SubDomain);

            if (account != null)
            {
                var webhookIds = account.WebHookUri.Split(",");

                foreach (var id in webhookIds)
                {
                    await _shopifyProvider.DeleteWebhookSubscriptionAsync(tokenResponse.AccessToken, account.WebHookUri, long.Parse(id));
                }
            }

            if (result.Data)
            {
                await _accountService.DisConnectAsync(request.LocationID, request.UserTokenDetails);
            }

            var webhookFulfield = await _shopifyProvider.CreateOrderFulfieldWebhookAsync(tokenResponse.AccessToken,
                _applicationSettings.Shopify.WebhookCallBack + "orders-fulfield" + $"?locationID={request.LocationID}&tenantId={request.UserTokenDetails.TenantID}");

            var webhookPaid = await _shopifyProvider.CreateOrderPaidWebhookAsync(tokenResponse.AccessToken,
                _applicationSettings.Shopify.WebhookCallBack + "orders-paid" + $"?locationID={request.LocationID}&tenantId={request.UserTokenDetails.TenantID}");

            request.RefreshToken = tokenResponse.AccessToken;
            request.AuthCode = request.AuthCode;
            request.WebHookUri = webhookPaid.Id + "," + webhookFulfield.Id;

            await _accountService.ConnectAsync(request);

            await SavePreviousScheduledEventsAsync(request, tokenResponse);
        }

        public async Task DisconnetAsync(string locationID, UserTokenDetails userTokenDetails)
        {
            var accountDetail = await _accountService.Detail(locationID, userTokenDetails.TenantID);

            await _accountService.DisConnectAsync(locationID, userTokenDetails);

            await _eventService.DeleteList(userTokenDetails.TenantID, locationID);

            var WebhookId = locationID.Split(",");

            foreach (var id in WebhookId)
            {
                await _shopifyProvider.DeleteWebhookSubscriptionAsync(accountDetail.RefreshToken, accountDetail.WebHookUri, long.Parse(id));
            }
        }

        public async Task SaveEventAsync(EventWebhookCallback request, string locationID, string tenantID, string eventType)
        {
            var accountDetail = await _accountService.Detail(locationID, tenantID);

            await _eventService.Save(request.MapToEventDto(accountDetail, eventType));
        }

        private async Task SavePreviousScheduledEventsAsync(AccountConnectDto request, AccessTokenResponse tokenResponse)
        {
            var eventInviteesResult = await _shopifyProvider.GetOrdersListAsync(tokenResponse.AccessToken);

            foreach (var order in eventInviteesResult.Items.Where(x => x.FinancialStatus == "paid" || x.FulfillmentStatus == "fulfilled"))
            {
                string eventStatus = "";
                DateTime eventDate = DateTime.Now;

                if (order.FinancialStatus != null)
                {
                    eventStatus = order.FulfillmentStatus.ToString();
                    eventDate = Convert.ToDateTime(order.ProcessedAt);
                }
                else if (order.FulfillmentStatus != null)
                {
                    eventStatus= order.FinancialStatus.ToString();
                    eventDate = Convert.ToDateTime(order.CreatedAt);
                }
               
                await _eventService.Save(EventMapper.MapToEventDto(request, order, eventStatus, eventDate));
            }
        }
    }
}
