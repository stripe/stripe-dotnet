// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceLineItemParentContractDetailsTerm : StripeEntity<InvoiceLineItemParentContractDetailsTerm>
    {
        /// <summary>
        /// Whether the term supplies the source price or an applied override.
        /// One of: <c>override</c>, or <c>source</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("role")]
        [STJS.JsonPropertyName("role")]
        public string Role { get; set; }

        /// <summary>
        /// The contract term applied to this item.
        /// </summary>
        [JsonProperty("term")]
        [STJS.JsonPropertyName("term")]
        public string Term { get; set; }
    }
}
