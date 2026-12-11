// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a capability's requirements change.
    /// </summary>
    public class V1CapabilityRequirementsChangedEventNotification : V2.Core.EventNotification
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
        public Task<Capability> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Capability>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Capability FetchRelatedObject()
        {
            return this.FetchRelatedObject<Capability>(this.RelatedObject);
        }

        public V1CapabilityRequirementsChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1CapabilityRequirementsChangedEvent>();
        }

        public Task<V1CapabilityRequirementsChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CapabilityRequirementsChangedEvent>();
        }
    }
}
