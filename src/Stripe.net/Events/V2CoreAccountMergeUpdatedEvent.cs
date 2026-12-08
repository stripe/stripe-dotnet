// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when an Account Merge changes without a status transition, for example when its
    /// errors or parameters change. Status transitions use the dedicated succeeded, failed,
    /// pending, and reverted events instead.
    /// </summary>
    public class V2CoreAccountMergeUpdatedEvent : V2.Core.Event
    {
        /// <summary>
        /// Data for the v2.core.account_merge.updated event.
        /// </summary>
        [JsonProperty("data")]
        [STJS.JsonPropertyName("data")]
        public V2CoreAccountMergeUpdatedEventData Data { get; set; }

        /// <summary>
        /// Object containing the reference to API resource relevant to the event.
        /// </summary>
        [JsonProperty("related_object")]
        [STJS.JsonPropertyName("related_object")]
        public V2.Core.EventRelatedObject RelatedObject { get; set; }

        /// <summary>
        /// Asynchronously retrieves the related object from the API. Make an API request on every
        /// call.
        /// </summary>
        public Task<V2.Core.AccountMerge> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<V2.Core.AccountMerge>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public V2.Core.AccountMerge FetchRelatedObject()
        {
            return this.FetchRelatedObject<V2.Core.AccountMerge>(this.RelatedObject);
        }
    }
}
