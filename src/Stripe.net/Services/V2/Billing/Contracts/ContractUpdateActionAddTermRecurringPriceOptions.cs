// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermRecurringPriceOptions : INestedOptions
    {
        /// <summary>
        /// When the term ends. If you omit it, the term is open-ended and continues until you
        /// manually end it or cancel the contract.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionAddTermRecurringPriceEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// The ID of a recurring price, for example <c>price_123</c>. The price sets the amount and
        /// the billing interval, such as $20 per seat each month. The price must support the
        /// contract's currency. You can't change the price after you create the term. To bill a
        /// different price, add a new term and end this one.
        /// </summary>
        [JsonProperty("price")]
        [STJS.JsonPropertyName("price")]
        public string Price { get; set; }

        /// <summary>
        /// The number of units, for example <c>"50"</c> for 50 seats. Defaults to <c>"1"</c>.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// When the term starts. Use <c>now</c> to start at the current time, or <c>timestamp</c>
        /// to start at a specific time.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionAddTermRecurringPriceStartsAtOptions StartsAt { get; set; }
    }
}
