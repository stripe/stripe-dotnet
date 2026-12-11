// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermRecurringPrice : StripeEntity<ContractTermRecurringPrice>
    {
        /// <summary>
        /// The exclusive end of the term. Empty if the term is open-ended.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractTermRecurringPriceEndsAt EndsAt { get; set; }

        /// <summary>
        /// The ID of the recurring price to bill, for example <c>price_123</c>. The price sets the
        /// amount and the billing interval, such as $20 per seat each month.
        /// </summary>
        [JsonProperty("price")]
        [STJS.JsonPropertyName("price")]
        public string Price { get; set; }

        /// <summary>
        /// The current number of units, as a decimal string. For example, <c>"50"</c> for 50 seats.
        /// To see how the quantity changed over time, use the List contract term quantity changes
        /// endpoint.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// When the term starts.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractTermRecurringPriceStartsAt StartsAt { get; set; }
    }
}
