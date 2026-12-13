namespace Voltix.Services
{
    public class CheckoutSessionResult
    {
        public bool Success { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
