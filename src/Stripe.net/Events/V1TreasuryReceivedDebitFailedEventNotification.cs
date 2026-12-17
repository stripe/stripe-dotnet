// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a received_debit transitions to failed state.
    /// </summary>
    public class V1TreasuryReceivedDebitFailedEventNotification : V2.Core.EventNotification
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
        public Task<Treasury.ReceivedDebit> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Treasury.ReceivedDebit>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Treasury.ReceivedDebit FetchRelatedObject()
        {
            return this.FetchRelatedObject<Treasury.ReceivedDebit>(this.RelatedObject);
        }

        public V1TreasuryReceivedDebitFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1TreasuryReceivedDebitFailedEvent>();
        }

        public Task<V1TreasuryReceivedDebitFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1TreasuryReceivedDebitFailedEvent>();
        }
    }
}
