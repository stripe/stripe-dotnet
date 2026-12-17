// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermPricingOverride : StripeEntity<ContractTermPricingOverride>
    {
        /// <summary>
        /// Rules that choose which terms the override applies to. If this is empty, the override
        /// applies to all <c>recurring_price</c> and <c>scheduled_fee</c> terms on the contract.
        /// </summary>
        [JsonProperty("criteria")]
        [STJS.JsonPropertyName("criteria")]
        public List<ContractTermPricingOverrideCriterion> Criteria { get; set; }

        /// <summary>
        /// When the override stops changing prices. Empty if the override is open-ended.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractTermPricingOverrideEndsAt EndsAt { get; set; }

        /// <summary>
        /// How much to multiply the price by. Present when <c>type</c> is <c>multiply</c>.
        /// </summary>
        [JsonProperty("multiply")]
        [STJS.JsonPropertyName("multiply")]
        public ContractTermPricingOverrideMultiply Multiply { get; set; }

        /// <summary>
        /// The new price. Present when <c>type</c> is <c>overwrite</c>.
        /// </summary>
        [JsonProperty("overwrite")]
        [STJS.JsonPropertyName("overwrite")]
        public ContractTermPricingOverrideOverwrite Overwrite { get; set; }

        /// <summary>
        /// Decides which override wins when more than one override applies to the same term at the
        /// same time. Lower numbers win. An override without a priority loses to any override that
        /// has one. If two overrides have the same priority, or neither has one, an
        /// <c>overwrite</c> override wins over a <c>multiply</c> override. If they're also the same
        /// type, the override that comes first in the contract's list of terms wins. Overrides
        /// don't combine: only the winning override changes the price.
        /// </summary>
        [JsonProperty("priority")]
        [STJS.JsonPropertyName("priority")]
        public long? Priority { get; set; }

        /// <summary>
        /// When the override starts to change prices.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractTermPricingOverrideStartsAt StartsAt { get; set; }

        /// <summary>
        /// How the override changes the price. With <c>multiply</c>, Stripe multiplies the original
        /// price by a factor, for example <c>0.8</c> for 20% off. With <c>overwrite</c>, Stripe
        /// replaces the original price with a new price.
        /// One of: <c>multiply</c>, or <c>overwrite</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
