// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a card is delivered.
    /// </summary>
    public class V1IssuingCardCardDeliveredEventNotification : V2.Core.EventNotification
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
        public Task<Issuing.Card> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Issuing.Card>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Issuing.Card FetchRelatedObject()
        {
            return this.FetchRelatedObject<Issuing.Card>(this.RelatedObject);
        }

        public V1IssuingCardCardDeliveredEvent FetchEvent()
        {
            return this.FetchEvent<V1IssuingCardCardDeliveredEvent>();
        }

        public Task<V1IssuingCardCardDeliveredEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1IssuingCardCardDeliveredEvent>();
        }
    }
}
