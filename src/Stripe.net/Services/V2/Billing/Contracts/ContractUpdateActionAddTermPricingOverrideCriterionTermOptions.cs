// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermPricingOverrideCriterionTermOptions : INestedOptions, IHasId
    {
        /// <summary>
        /// The ID of the term, for example <c>ctrm_123</c>. Required when <c>type</c> is <c>id</c>.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// The <c>lookup_key</c> of the term, for example <c>seats</c>. Required when <c>type</c>
        /// is <c>lookup_key</c>.
        /// </summary>
        [JsonProperty("lookup_key")]
        [STJS.JsonPropertyName("lookup_key")]
        public string LookupKey { get; set; }

        /// <summary>
        /// How you identify the term: <c>id</c> or <c>lookup_key</c>.
        /// One of: <c>id</c>, or <c>lookup_key</c>.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
