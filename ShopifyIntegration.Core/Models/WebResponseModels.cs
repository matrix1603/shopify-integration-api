namespace ShopifyIntegration.Core
{
    public class WebResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public T? Data { get; set; }
    }
}