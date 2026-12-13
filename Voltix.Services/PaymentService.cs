using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Voltix.Services.Interfaces;

namespace Voltix.Services
{
    public class PaymentService : IPaymentService
    {
        private static readonly HttpClient Http = new HttpClient();
        private const string SessionsUrl = "https://api.stripe.com/v1/checkout/sessions";

        private readonly string _secretKey;
        private readonly string _publishableKey;

        public PaymentService(string secretKey, string publishableKey)
        {
            _secretKey = secretKey;
            _publishableKey = publishableKey;
        }

        public string PublishableKey
        {
            get { return _publishableKey; }
        }

        public bool IsConfigured()
        {
            return !string.IsNullOrWhiteSpace(_secretKey);
        }

        // we never see the card: Stripe hosts the payment page and we only get the session back
        public async Task<CheckoutSessionResult> CreateCheckoutSessionAsync(decimal amount, string currency, string description, string orderReference, string successUrl, string cancelUrl)
        {
            var result = new CheckoutSessionResult();

            if (!IsConfigured())
            {
                result.Message = "الدفع بالكارد مش متظبط: مفيش Secret Key في appsettings.json.";
                return result;
            }

            try
            {
                // Stripe wants the amount in the smallest unit, so 1500.50 LE = 150050
                long minorUnits = (long)Math.Round(amount * 100);

                var form = new Dictionary<string, string>();
                form.Add("mode", "payment");
                form.Add("success_url", successUrl);
                form.Add("cancel_url", cancelUrl);
                form.Add("client_reference_id", orderReference);
                form.Add("line_items[0][quantity]", "1");
                form.Add("line_items[0][price_data][currency]", currency);
                form.Add("line_items[0][price_data][unit_amount]", minorUnits.ToString());
                form.Add("line_items[0][price_data][product_data][name]", description);

                using (var request = new HttpRequestMessage(HttpMethod.Post, SessionsUrl))
                {
                    string basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(_secretKey + ":"));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
                    request.Content = new FormUrlEncodedContent(form);

                    var response = await Http.SendAsync(request);
                    string body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        result.Message = "Stripe رفض إنشاء صفحة الدفع. جرب الدفع عند الاستلام أو إنستاباي.";
                        return result;
                    }

                    using (var json = JsonDocument.Parse(body))
                    {
                        result.SessionId = ReadText(json.RootElement, "id");
                        result.Url = ReadText(json.RootElement, "url");
                    }

                    result.Success = result.Url.Length > 0;

                    if (!result.Success)
                    {
                        result.Message = "Stripe رجع رد مفيهوش رابط دفع.";
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = "مش قادر أوصل لـ Stripe: " + ex.Message;
                return result;
            }
        }

        // after the customer comes back we ask Stripe if the session is really paid
        public async Task<PaymentStatus> GetSessionStatusAsync(string sessionId)
        {
            var status = new PaymentStatus();

            if (!IsConfigured())
            {
                status.Message = "الدفع بالكارد مش متظبط.";
                return status;
            }

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, SessionsUrl + "/" + sessionId))
                {
                    string basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(_secretKey + ":"));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);

                    var response = await Http.SendAsync(request);
                    string body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        status.Message = "مش قادر أتأكد من الدفع عند Stripe.";
                        return status;
                    }

                    using (var json = JsonDocument.Parse(body))
                    {
                        var root = json.RootElement;
                        status.Paid = ReadText(root, "payment_status") == "paid";
                        status.PaymentIntentId = ReadText(root, "payment_intent");
                        status.ClientReference = ReadText(root, "client_reference_id");

                        JsonElement total;
                        if (root.TryGetProperty("amount_total", out total) && total.ValueKind == JsonValueKind.Number)
                        {
                            status.AmountTotal = total.GetInt64();
                        }
                    }

                    return status;
                }
            }
            catch (Exception ex)
            {
                status.Message = "مش قادر أوصل لـ Stripe: " + ex.Message;
                return status;
            }
        }

        private static string ReadText(JsonElement element, string name)
        {
            JsonElement value;

            if (element.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString() ?? "";
            }

            return "";
        }
    }
}
