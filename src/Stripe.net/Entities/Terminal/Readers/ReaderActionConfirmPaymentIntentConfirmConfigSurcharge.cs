// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderActionConfirmPaymentIntentConfirmConfigSurcharge : StripeEntity<ReaderActionConfirmPaymentIntentConfirmConfigSurcharge>
    {
        /// <summary>
        /// Surcharge amount to be used when confirming the PaymentIntent.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// The consent information for the surcharge.
        /// </summary>
        [JsonProperty("consent")]
        [STJS.JsonPropertyName("consent")]
        public ReaderActionConfirmPaymentIntentConfirmConfigSurchargeConsent Consent { get; set; }
    }
}
