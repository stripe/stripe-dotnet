// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionRemoveTermOptions : INestedOptions
    {
        /// <summary>
        /// The term to remove, by ID or <c>lookup_key</c>. On a <c>draft</c> contract, you can
        /// remove any <c>recurring_price</c>, <c>pricing_override</c>, or <c>scheduled_fee</c>
        /// term. On an <c>active</c> contract, you can remove a <c>recurring_price</c> or
        /// <c>pricing_override</c> term only before it starts, and a <c>scheduled_fee</c> term only
        /// before its first bill time.
        /// </summary>
        [JsonProperty("term")]
        [STJS.JsonPropertyName("term")]
        public ContractUpdateActionRemoveTermTermOptions Term { get; set; }
    }
}
