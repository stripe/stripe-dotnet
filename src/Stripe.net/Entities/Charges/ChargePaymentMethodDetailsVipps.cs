// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ChargePaymentMethodDetailsVipps : StripeEntity<ChargePaymentMethodDetailsVipps>
    {
        /// <summary>
        /// Internal card details.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public ChargePaymentMethodDetailsVippsCard Card { get; set; }

        /// <summary>
        /// ID of the multi-use Mandate created by, or used to make, this Vipps payment.
        /// </summary>
        [JsonProperty("mandate")]
        [STJS.JsonPropertyName("mandate")]
        public string Mandate { get; set; }

        /// <summary>
        /// Information about the multicapture capability of the payment method.
        /// </summary>
        [JsonProperty("multicapture")]
        [STJS.JsonPropertyName("multicapture")]
        public ChargePaymentMethodDetailsVippsMulticapture Multicapture { get; set; }

        /// <summary>
        /// The order reference that will be displayed to customers in the Vipps application.
        /// </summary>
        [JsonProperty("reference")]
        [STJS.JsonPropertyName("reference")]
        public string Reference { get; set; }
    }
}
