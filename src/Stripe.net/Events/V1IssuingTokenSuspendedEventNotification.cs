// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a network token is suspended.
    /// </summary>
    public class V1IssuingTokenSuspendedEventNotification : V2.Core.EventNotification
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
        public Task<Issuing.Token> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Issuing.Token>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Issuing.Token FetchRelatedObject()
        {
            return this.FetchRelatedObject<Issuing.Token>(this.RelatedObject);
        }

        public V1IssuingTokenSuspendedEvent FetchEvent()
        {
            return this.FetchEvent<V1IssuingTokenSuspendedEvent>();
        }

        public Task<V1IssuingTokenSuspendedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1IssuingTokenSuspendedEvent>();
        }
    }
}
