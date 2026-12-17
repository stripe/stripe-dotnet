// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentIntentPaymentMethodOptionsCardNetworkTokenOptions : INestedOptions
    {
        /// <summary>
        /// The cryptogram, also known as the "token authentication verification value" (TAVV). This
        /// value is base64-encoded and is retrieved from your Token Service Provider.
        /// </summary>
        [JsonProperty("cryptogram")]
        [STJS.JsonPropertyName("cryptogram")]
        public string Cryptogram { get; set; }

        /// <summary>
        /// The dynamic CVC (dCVC) for an externally provisioned American Express or Discover
        /// network token. This is a 3 to 6 digit one-time value retrieved from your Token Service
        /// Provider, and is the credential those networks use in place of a cryptogram. It is not
        /// the card's CVC.
        /// </summary>
        [JsonProperty("dynamic_cvc")]
        [STJS.JsonPropertyName("dynamic_cvc")]
        public string DynamicCvc { get; set; }

        /// <summary>
        /// The Electronic Commerce Indicator (ECI) is returned by your Token Service Provider along
        /// with a cryptogram for some networks. Please note that if used alongside 3-D Secure, this
        /// ECI should still be the ECI returned by your Token Service Provider.
        /// One of: <c>02</c>, <c>05</c>, <c>06</c>, <c>07</c>, or <c>20</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("electronic_commerce_indicator")]
        [STJS.JsonPropertyName("electronic_commerce_indicator")]
        public string ElectronicCommerceIndicator { get; set; }
    }
}
