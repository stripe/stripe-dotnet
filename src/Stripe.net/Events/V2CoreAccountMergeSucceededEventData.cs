// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class V2CoreAccountMergeSucceededEventData : StripeEntity<V2CoreAccountMergeSucceededEventData>
    {
        /// <summary>
        /// The ID of the target Account.
        /// </summary>
        [JsonProperty("account_id")]
        [STJS.JsonPropertyName("account_id")]
        public string AccountId { get; set; }
    }
}
