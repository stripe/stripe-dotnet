// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderActionCollectPaymentMethodSurcharge : StripeEntity<ReaderActionCollectPaymentMethodSurcharge>
    {
        /// <summary>
        /// The maximum surcharge amount allowed for this PaymentIntent. Not returned when surcharge
        /// validation is disabled.
        /// </summary>
        [JsonProperty("maximum_amount")]
        [STJS.JsonPropertyName("maximum_amount")]
        public long MaximumAmount { get; set; }

        /// <summary>
        /// Whether a surcharge can be applied to this PaymentIntent.
        /// One of: <c>available</c>, or <c>unavailable</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
