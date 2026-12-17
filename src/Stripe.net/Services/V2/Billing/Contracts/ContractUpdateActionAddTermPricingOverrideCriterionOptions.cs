// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermPricingOverrideCriterionOptions : INestedOptions
    {
        /// <summary>
        /// The terms that the rule names, by ID or <c>lookup_key</c>. For example, <c>[{type:
        /// "lookup_key", lookup_key: "seats"}]</c>. Each entry must name a <c>recurring_price</c>
        /// or <c>scheduled_fee</c> term. A pricing override can't apply to another pricing
        /// override. If you omit it, the rule selects all <c>recurring_price</c> and
        /// <c>scheduled_fee</c> terms.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public List<ContractUpdateActionAddTermPricingOverrideCriterionTermOptions> Terms { get; set; }

        /// <summary>
        /// Whether the rule selects terms (<c>include</c>) or removes them from the selection
        /// (<c>exclude</c>).
        /// One of: <c>exclude</c>, or <c>include</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
