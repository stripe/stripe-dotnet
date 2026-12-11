// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermPricingOverrideOverwriteTierOptions : INestedOptions
    {
        /// <summary>
        /// A fixed amount for the tier in the smallest currency unit, as a decimal string. With
        /// <c>graduated</c>, Stripe adds the flat amount of each tier that the quantity reaches.
        /// With <c>volume</c>, Stripe adds only the flat amount of the selected tier. Must not be
        /// negative.
        /// </summary>
        [JsonProperty("flat_amount_decimal")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("flat_amount_decimal")]
        public decimal? FlatAmountDecimal { get; set; }

        /// <summary>
        /// The price of each unit in this tier in the smallest currency unit, as a decimal string.
        /// Must not be negative.
        /// </summary>
        [JsonProperty("unit_amount_decimal")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("unit_amount_decimal")]
        public decimal? UnitAmountDecimal { get; set; }

        /// <summary>
        /// The largest quantity in this tier, as a positive whole number. The tier includes this
        /// quantity. Leave it out on the last tier, which has no upper limit.
        /// </summary>
        [JsonProperty("up_to")]
        [JsonConverter(typeof(Int64StringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("up_to")]
        public long? UpTo { get; set; }
    }
}
