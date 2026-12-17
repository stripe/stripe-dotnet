// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a mandate becomes inactive.
    /// </summary>
    public class V1MandateInactiveEventNotification : V2.Core.EventNotification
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
        public Task<Mandate> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Mandate>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Mandate FetchRelatedObject()
        {
            return this.FetchRelatedObject<Mandate>(this.RelatedObject);
        }

        public V1MandateInactiveEvent FetchEvent()
        {
            return this.FetchEvent<V1MandateInactiveEvent>();
        }

        public Task<V1MandateInactiveEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1MandateInactiveEvent>();
        }
    }
}
