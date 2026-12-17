// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationPaymentDetailsPaymentMethodDetailsPaypal : StripeEntity<PaymentEvaluationPaymentDetailsPaymentMethodDetailsPaypal>
    {
        /// <summary>
        /// Two-letter ISO code representing the buyer's country.
        /// </summary>
        [JsonProperty("country")]
        [STJS.JsonPropertyName("country")]
        public string Country { get; set; }

        /// <summary>
        /// PayPal account owner's email.
        /// </summary>
        [JsonProperty("payer_email")]
        [STJS.JsonPropertyName("payer_email")]
        public string PayerEmail { get; set; }

        /// <summary>
        /// PayPal account PayerID. This identifier uniquely identifies the PayPal customer.
        /// </summary>
        [JsonProperty("payer_id")]
        [STJS.JsonPropertyName("payer_id")]
        public string PayerId { get; set; }

        /// <summary>
        /// PayPal account owner's full name.
        /// </summary>
        [JsonProperty("payer_name")]
        [STJS.JsonPropertyName("payer_name")]
        public string PayerName { get; set; }
    }
}
