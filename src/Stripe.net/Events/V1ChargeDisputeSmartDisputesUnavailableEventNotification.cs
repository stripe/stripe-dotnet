// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when Smart Disputes is unavailable for a dispute.
    /// </summary>
    public class V1ChargeDisputeSmartDisputesUnavailableEventNotification : V2.Core.EventNotification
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
        public Task<Dispute> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Dispute>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Dispute FetchRelatedObject()
        {
            return this.FetchRelatedObject<Dispute>(this.RelatedObject);
        }

        public V1ChargeDisputeSmartDisputesUnavailableEvent FetchEvent()
        {
            return this.FetchEvent<V1ChargeDisputeSmartDisputesUnavailableEvent>();
        }

        public Task<V1ChargeDisputeSmartDisputesUnavailableEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1ChargeDisputeSmartDisputesUnavailableEvent>();
        }
    }
}
