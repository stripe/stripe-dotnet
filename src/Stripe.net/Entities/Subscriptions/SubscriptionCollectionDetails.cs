// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class SubscriptionCollectionDetails : StripeEntity<SubscriptionCollectionDetails>
    {
        /// <summary>
        /// Information about a collection issue requiring attention, if any.
        /// </summary>
        [JsonProperty("requires_attention")]
        [STJS.JsonPropertyName("requires_attention")]
        public SubscriptionCollectionDetailsRequiresAttention RequiresAttention { get; set; }
    }
}
