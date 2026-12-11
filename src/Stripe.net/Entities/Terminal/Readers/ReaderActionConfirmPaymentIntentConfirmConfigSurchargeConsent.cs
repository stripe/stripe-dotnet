// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderActionConfirmPaymentIntentConfirmConfigSurchargeConsent : StripeEntity<ReaderActionConfirmPaymentIntentConfirmConfigSurchargeConsent>
    {
        /// <summary>
        /// Surcharge amount to be used when confirming the PaymentIntent.
        /// One of: <c>disabled</c>, or <c>enabled</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("collection")]
        [STJS.JsonPropertyName("collection")]
        public string Collection { get; set; }

        /// <summary>
        /// The notice to display to the customer when collecting consent for surcharging.
        /// </summary>
        [JsonProperty("notice")]
        [STJS.JsonPropertyName("notice")]
        public string Notice { get; set; }
    }
}
