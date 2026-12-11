// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a person's address changes.
    /// </summary>
    public class V1PersonAddressChangedEventNotification : V2.Core.EventNotification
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
        public Task<Person> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Person>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Person FetchRelatedObject()
        {
            return this.FetchRelatedObject<Person>(this.RelatedObject);
        }

        public V1PersonAddressChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1PersonAddressChangedEvent>();
        }

        public Task<V1PersonAddressChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PersonAddressChangedEvent>();
        }
    }
}
