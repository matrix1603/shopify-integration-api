using ShopifyIntegration.Core.Auth;

namespace ShopifyIntegration.Core
{
    public class AccountConnectInputDto
    {
        public string? LocationID { get; set; }

        public string AuthCode { get; set; }

        public string SubDomain { get; set; }
    }

    public class AccountConnectDto
    {
        public UserTokenDetails UserTokenDetails { get; set; } = new UserTokenDetails();

        public string? LocationID { get; set; }

        public string AuthCode { get; set; }

        public string SubDomain { get; set; }

        public string? RefreshToken { get; set; }

        public string? TokenExpireDate { get; set; }

        public string? WebHookUri { get; set; } //TODO may be json metadata field
    }
}
