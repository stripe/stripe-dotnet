// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ChargePaymentMethodDetailsVippsMulticapture : StripeEntity<ChargePaymentMethodDetailsVippsMulticapture>
    {
        /// <summary>
        /// Indicates whether multicapture is supported. Can be <c>available</c> or
        /// <c>unavailable</c>.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
