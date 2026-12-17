// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTerms : StripeEntity<ContractTerms>
    {
        /// <summary>
        /// The terms.
        /// </summary>
        [JsonProperty("data")]
        [STJS.JsonPropertyName("data")]
        public List<ContractTerm> Data { get; set; }

        /// <summary>
        /// Whether the contract has more terms than this list includes. Use the List contract terms
        /// API to get more terms.
        /// </summary>
        [JsonProperty("has_more")]
        [STJS.JsonPropertyName("has_more")]
        public bool HasMore { get; set; }
    }
}
