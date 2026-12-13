namespace Voltix.Services.Interfaces
{
    public interface IPaymentService
    {
        bool IsConfigured();
        Task<CheckoutSessionResult> CreateCheckoutSessionAsync(decimal amount, string currency, string description, string orderReference, string successUrl, string cancelUrl);
        Task<PaymentStatus> GetSessionStatusAsync(string sessionId);
    }
}
