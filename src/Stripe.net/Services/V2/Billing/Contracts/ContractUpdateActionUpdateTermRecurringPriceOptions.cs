// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermRecurringPriceOptions : INestedOptions
    {
        /// <summary>
        /// A new end time. For example, use <c>{type: "now"}</c> to end the term at the current
        /// time, or <c>{type: "never"}</c> to remove its end date.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionUpdateTermRecurringPriceEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// The new number of units, for example <c>"60"</c> for 60 seats. For a term that has
        /// started, the new quantity takes effect at the current time, and Stripe prorates the
        /// change. For a term that hasn't started, this changes its starting quantity. You can't
        /// change the quantity of a term that has ended.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// A new start time. You can change it only before the term starts.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionUpdateTermRecurringPriceStartsAtOptions StartsAt { get; set; }
    }
}
