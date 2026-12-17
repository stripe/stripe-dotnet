// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermPricingOverrideCriterion : StripeEntity<ContractTermPricingOverrideCriterion>
    {
        /// <summary>
        /// The IDs of the <c>recurring_price</c> and <c>scheduled_fee</c> terms that the rule
        /// names.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public List<string> Terms { get; set; }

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
