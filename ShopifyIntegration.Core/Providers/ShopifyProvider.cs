using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ShopifySharp;
using ShopifySharp.Lists;
using static System.Net.Mime.MediaTypeNames;

namespace ShopifyIntegration.Core
{
    public class ShopifyProvider : IShopifyProvider
    {
        private readonly string _apiBaseUrl;
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _applicationSettingsConfiguration;

        public ShopifyProvider(HttpClient httpClient, IOptions<ApplicationSettings> applicationSettingsConfiguration)
        {
            _applicationSettingsConfiguration = applicationSettingsConfiguration.Value;
            _httpClient = httpClient;
            _apiBaseUrl = _applicationSettingsConfiguration.Shopify.ApiUrl;
        }

        public async Task<AccessTokenResponse> GetTokenAsync(string code, string subdomain)
        {
            try
            {
                var request = new AccessTokenRequest
                {
                    Code = code,
                };

                var tokenFormat = $"{_applicationSettingsConfiguration.Shopify.ClientId}:{_applicationSettingsConfiguration.Shopify.ClientSecret}";
                var token = Convert.ToBase64String(Encoding.ASCII.GetBytes(tokenFormat));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);

                var json = JsonSerializer.Serialize(request);

                var requestContent = new StringContent(json, Encoding.UTF8, Application.Json);

                using var response = await _httpClient.PostAsync(new Uri($"https://{subdomain}{_applicationSettingsConfiguration.Shopify.OauthTokenUri}/access_token"),
                                                                                                                  requestContent);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                return JsonSerializer.Deserialize<AccessTokenResponse>(content);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<AccessTokenResponse> RefreshAccessTokenAsync(string refreshToken, string authCode)
        {
            try
            {
                var request = new RefreshTokenTokenRequest
                {
                    GrantType = "refresh_token",
                    Code = authCode,
                    RefreshToken = refreshToken
                };

                var tokenFormat = $"{_applicationSettingsConfiguration.Shopify.ClientId}:{_applicationSettingsConfiguration.Shopify.ClientSecret}";
                var token = Convert.ToBase64String(Encoding.ASCII.GetBytes(tokenFormat));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);

                var json = JsonSerializer.Serialize(request);

                var requestContent = new StringContent(json, Encoding.UTF8, Application.Json);

                using var response = await _httpClient.PostAsync(new Uri($"{_applicationSettingsConfiguration.Shopify.OauthTokenUri}/access_token"),
                    requestContent);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);

                return JsonSerializer.Deserialize<AccessTokenResponse>(content);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task RevokeAccessTokenAsync(string token)
        {
            try
            {
                SetToken(token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{_applicationSettingsConfiguration.Shopify.OauthTokenUri}/access_token"),
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>()
                    {
                        { "client_id", _applicationSettingsConfiguration.Shopify.ClientId },
                        { "client_secret", _applicationSettingsConfiguration.Shopify.ClientSecret },
                        { "token", token},
                    })
                };

                using var response = await _httpClient.SendAsync(request);

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(content);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Webhook> CreateOrderFulfieldWebhookAsync(string token, string callback)
        {
            try
            {
                string webHookUrl = string.Format($"{_applicationSettingsConfiguration.Shopify.ApiUrl}/api/2023-04/webhooks.json");

                var webhook = new WebhookService(webHookUrl, token);

                var request = new Webhook
                {
                    Address = callback,
                    Format = "json",
                    Topic = "orders/fulfilled"
                };

                var response = await webhook.CreateAsync(request);

                return response;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Webhook> CreateOrderPaidWebhookAsync(string token, string callback)
        {
            try
            {
                string webHookUrl = string.Format($"{_applicationSettingsConfiguration.Shopify.ApiUrl}/api/2023-04/webhooks.json");

                var webhook = new WebhookService(webHookUrl, token);

                var request = new Webhook
                {
                    Address = callback,
                    Format = "json",
                    Topic = "orders/paid"
                };

                var response = await webhook.CreateAsync(request);

                return response;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> DeleteWebhookSubscriptionAsync(string token, string uuid, long id)
        {
            try
            {
                string webHookUrl = string.Format($"{_applicationSettingsConfiguration.Shopify.ApiUrl}/api/2023-04/webhooks.json");

                var webhook = new WebhookService(webHookUrl, token);

                var response = webhook.DeleteAsync(id);

                return response.ToString();

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ListResult<Order>?> GetOrdersListAsync(string token)
        {
            try
            {
                var service = new OrderService(_apiBaseUrl, token);

                var result = await service.ListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string GetConnectLink(string subdomain)
        {
            return $"https://{subdomain}{_applicationSettingsConfiguration.Shopify.OauthAuthorize}?client_id={_applicationSettingsConfiguration.Shopify.ClientId}&scope={_applicationSettingsConfiguration.Shopify.Scope}&redirect_uri={_applicationSettingsConfiguration.Shopify.CallBackUrl}";
        }

        private void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}