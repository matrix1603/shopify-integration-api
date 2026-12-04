namespace ShopifyIntegration.Core
{
    public class ApplicationSettings
    {
        public Settings Settings { get; set; }
        public Shopify Shopify { get; set; }
    }

    public class Settings
    {
        public string BaseDomainUrl { get; set; }
    }

    public class Shopify
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string WebhookCallBack { get; set; }
        public string CallBackUrl { get; set; }
        public string OauthTokenUri { get; set; }
        public string ApiUrl { get; set; }
        public string OauthAuthorize { get; set; }

        public string Scope { get; set; }

        public string GrantType { get; set; }
        public string LoginRedirectUrlPath { get; set; }
    }
}
