// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when an Account Merge changes without a status transition, for example when its
    /// errors or parameters change. Status transitions use the dedicated succeeded, failed,
    /// pending, and reverted events instead.
    /// </summary>
    public class V2CoreAccountMergeUpdatedEventNotification : V2.Core.EventNotification
    {
        /// <summary>
        /// Object containing the reference to API resource relevant to the event.
        /// </summary>
        [JsonProperty("related_object")]
        [STJS.JsonPropertyName("related_object")]
        public V2.Core.EventNotificationRelatedObject RelatedObject { get; set; }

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

        public V2CoreAccountMergeUpdatedEvent FetchEvent()
        {
            return this.FetchEvent<V2CoreAccountMergeUpdatedEvent>();
        }

        public Task<V2CoreAccountMergeUpdatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2CoreAccountMergeUpdatedEvent>();
        }
    }
}
