// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionOptions : INestedOptions
    {
        /// <summary>
        /// A new term to add.
        /// </summary>
        [JsonProperty("add_term")]
        [STJS.JsonPropertyName("add_term")]
        public ContractUpdateActionAddTermOptions AddTerm { get; set; }

        /// <summary>
        /// A term to remove. On a <c>draft</c> contract, you can remove any <c>recurring_price</c>,
        /// <c>pricing_override</c>, or <c>scheduled_fee</c> term. On an <c>active</c> contract, you
        /// can remove a <c>recurring_price</c> or <c>pricing_override</c> term only before it
        /// starts, and a <c>scheduled_fee</c> term only before its first bill time.
        /// </summary>
        [JsonProperty("remove_term")]
        [STJS.JsonPropertyName("remove_term")]
        public ContractUpdateActionRemoveTermOptions RemoveTerm { get; set; }

        /// <summary>
        /// The kind of change: <c>add_term</c>, <c>update_term</c>, or <c>remove_term</c>. You must
        /// also send the attribute with the same name.
        /// One of: <c>add_term</c>, <c>remove_term</c>, or <c>update_term</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Changes to an existing term.
        /// </summary>
        [JsonProperty("update_term")]
        [STJS.JsonPropertyName("update_term")]
        public ContractUpdateActionUpdateTermOptions UpdateTerm { get; set; }
    }
}
