// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermPricingOverrideOverwriteOptions : INestedOptions
    {
        /// <summary>
        /// How the new price calculates the amount. With <c>per_unit</c>, each unit costs
        /// <c>unit_amount_decimal</c>. With <c>tiered</c>, the price depends on the quantity, as
        /// set in <c>tiers</c>.
        /// One of: <c>per_unit</c>, or <c>tiered</c>.
        /// </summary>
        [JsonProperty("billing_scheme")]
        [STJS.JsonPropertyName("billing_scheme")]
        public string BillingScheme { get; set; }

        /// <summary>
        /// The price tiers, from the lowest quantity to the highest. Leave out <c>up_to</c> on the
        /// last tier.
        /// </summary>
        [JsonProperty("tiers")]
        [STJS.JsonPropertyName("tiers")]
        public List<ContractUpdateActionAddTermPricingOverrideOverwriteTierOptions> Tiers { get; set; }

        /// <summary>
        /// How Stripe uses <c>tiers</c>: <c>graduated</c> or <c>volume</c>. Required when
        /// <c>billing_scheme</c> is <c>tiered</c>. For more information, see <a
        /// href="https://stripe.com/docs/subscriptions/pricing-models/tiered-pricing">tiered
        /// pricing</a>.
        /// One of: <c>graduated</c>, or <c>volume</c>.
        /// </summary>
        [JsonProperty("tiers_mode")]
        [STJS.JsonPropertyName("tiers_mode")]
        public string TiersMode { get; set; }

        /// <summary>
        /// The new price of one unit in the smallest currency unit, as a decimal string. For
        /// example, <c>"1500"</c> in <c>usd</c> is $15.00 per unit. Must not be negative.
        /// </summary>
        [JsonProperty("unit_amount_decimal")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("unit_amount_decimal")]
        public decimal? UnitAmountDecimal { get; set; }
    }
}
