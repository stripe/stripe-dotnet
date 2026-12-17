// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermScheduledFeeBillScheduleCustomOptions : INestedOptions
    {
        /// <summary>
        /// When Stripe bills this payment. Use type <c>now</c> to bill at the current time, or
        /// provide a specific timestamp. Stripe sets the time once per request, so a retry with the
        /// same idempotency key keeps the same time.
        /// </summary>
        [JsonProperty("bill_at")]
        [STJS.JsonPropertyName("bill_at")]
        public ContractUpdateActionUpdateTermScheduledFeeBillScheduleCustomBillAtOptions BillAt { get; set; }

        /// <summary>
        /// The number of units, as a decimal string. Must be greater than zero. Defaults to
        /// <c>"1"</c>.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// The price of one unit in the smallest currency unit, as a decimal string. For example,
        /// <c>"250000"</c> in <c>usd</c> is $2,500.00. Must be greater than zero.
        /// </summary>
        [JsonProperty("unit_amount_decimal")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("unit_amount_decimal")]
        public decimal? UnitAmountDecimal { get; set; }
    }
}
