// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermScheduledFeeBillScheduleCustom : StripeEntity<ContractTermScheduledFeeBillScheduleCustom>
    {
        /// <summary>
        /// When Stripe bills this payment.
        /// </summary>
        [JsonProperty("bill_at")]
        [STJS.JsonPropertyName("bill_at")]
        public ContractTermScheduledFeeBillScheduleCustomBillAt BillAt { get; set; }

        /// <summary>
        /// The number of units, as a decimal string. For example, a <c>unit_amount_decimal</c> of
        /// <c>"10000"</c> and a <c>quantity</c> of <c>"3"</c> bills $300.00 in <c>usd</c>.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// The price of one unit in the smallest currency unit, as a decimal string. For example,
        /// <c>"250000"</c> in <c>usd</c> is $2,500.00.
        /// </summary>
        [JsonProperty("unit_amount_decimal")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("unit_amount_decimal")]
        public decimal UnitAmountDecimal { get; set; }
    }
}
