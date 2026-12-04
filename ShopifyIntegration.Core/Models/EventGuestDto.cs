namespace ShopifyIntegration.Core;

public class EventGuestDto
{
    public string? FullName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    // can be null if phone number is provided
    public string? Email { get; set; }
    // can be null if email is provided
    // formated phone number +1555888999
    public string? PhoneNumber { get; set; }
}