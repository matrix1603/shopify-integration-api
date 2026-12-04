namespace ShopifyIntegration.Core;

public class LogErrorParams
{
    public string ApiName { get; set; }
    public string Endpoint { get; set; }
    public string ErrorMessage { get; set; }
    public string InnerException { get; set; }
}

public class LogMessageParams
{
    public string ApiName { get; set; }
    public string Endpoint { get; set; }
    public string Message { get; set; }
    public string Description { get; set; }
}