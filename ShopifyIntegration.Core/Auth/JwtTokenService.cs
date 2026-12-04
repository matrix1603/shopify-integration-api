using System.Security.Claims;

namespace ShopifyIntegration.Core.Auth;

/// <summary>
/// Caller identity taken from the validated JWT bearer token.
/// </summary>
public class UserTokenDetails
{
    public string? UserID { get; set; }
    public string? Email { get; set; }
    public string TenantID { get; set; } = string.Empty;
    public string LocationID { get; set; } = string.Empty;
}

/// <summary>
/// Reads the caller's tenant/location details from the claims of the
/// authenticated user. Token validation itself is done by the ASP.NET Core
/// JWT bearer middleware configured in Program.cs (see the "JWT" settings).
/// </summary>
public static class JwtTokenService
{
    public const string TenantIdClaim = "tenantId";
    public const string LocationIdClaim = "locationId";

    public static UserTokenDetails GetUserTokenDetails(ClaimsPrincipal user) => new()
    {
        UserID = Find(user, ClaimTypes.NameIdentifier, "sub"),
        Email = Find(user, ClaimTypes.Email, "email"),
        TenantID = Find(user, TenantIdClaim) ?? string.Empty,
        LocationID = Find(user, LocationIdClaim) ?? string.Empty
    };

    private static string? Find(ClaimsPrincipal user, params string[] claimTypes) =>
        claimTypes.Select(t => user.FindFirst(t)?.Value).FirstOrDefault(v => !string.IsNullOrEmpty(v));
}
