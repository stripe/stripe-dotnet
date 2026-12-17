// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractCreateTermPricingOverrideOptions : INestedOptions
    {
        /// <summary>
        /// Rules that choose which terms the override applies to. For example, <c>[{type:
        /// "include", terms: [{type: "lookup_key", lookup_key: "seats"}]}]</c> applies the override
        /// to the term with the lookup key <c>seats</c> only. If you omit it, the override applies
        /// to all <c>recurring_price</c> and <c>scheduled_fee</c> terms on the contract. You can't
        /// change it after you create the term.
        /// </summary>
        [JsonProperty("criteria")]
        [STJS.JsonPropertyName("criteria")]
        public List<ContractCreateTermPricingOverrideCriterionOptions> Criteria { get; set; }

        /// <summary>
        /// When the override stops changing prices. For example, to give a discount for the first
        /// three months, set a timestamp three months after <c>starts_at</c>. If you omit it, the
        /// override is open-ended.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractCreateTermPricingOverrideEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// How much to multiply the price by. Required when <c>type</c> is <c>multiply</c>. You
        /// can't change it after you create the term.
        /// </summary>
        [JsonProperty("multiply")]
        [STJS.JsonPropertyName("multiply")]
        public ContractCreateTermPricingOverrideMultiplyOptions Multiply { get; set; }

        /// <summary>
        /// The new price. Required when <c>type</c> is <c>overwrite</c>. You can't change it after
        /// you create the term.
        /// </summary>
        [JsonProperty("overwrite")]
        [STJS.JsonPropertyName("overwrite")]
        public ContractCreateTermPricingOverrideOverwriteOptions Overwrite { get; set; }

        /// <summary>
        /// Decides which override wins when more than one override applies to the same term at the
        /// same time. Lower numbers win, so <c>1</c> wins over <c>50</c>. Must be from 0 to 100. If
        /// you omit it, Stripe treats the override as having the lowest priority: it loses to any
        /// override that has a priority. Overrides don't combine: only the winning override changes
        /// the price. You can't change it after you create the term.
        /// </summary>
        [JsonProperty("priority")]
        [STJS.JsonPropertyName("priority")]
        public long? Priority { get; set; }

        /// <summary>
        /// When the override starts to change prices. Use <c>now</c> or <c>timestamp</c>.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractCreateTermPricingOverrideStartsAtOptions StartsAt { get; set; }

        /// <summary>
        /// How the override changes the price: <c>multiply</c> or <c>overwrite</c>. You must also
        /// send the attribute with the same name. You can't change it after you create the term.
        /// One of: <c>multiply</c>, or <c>overwrite</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
