namespace Voltix.Services
{
    public class PaymentStatus
    {
        public bool Paid { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;
        public string ClientReference { get; set; } = string.Empty;
        public long AmountTotal { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
