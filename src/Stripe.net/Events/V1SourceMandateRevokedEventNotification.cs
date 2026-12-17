// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a source's mandate is revoked by the payer.
    /// </summary>
    public class V1SourceMandateRevokedEventNotification : V2.Core.EventNotification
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
        public Task<Source> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Source>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Source FetchRelatedObject()
        {
            return this.FetchRelatedObject<Source>(this.RelatedObject);
        }

        public V1SourceMandateRevokedEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceMandateRevokedEvent>();
        }

        public Task<V1SourceMandateRevokedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceMandateRevokedEvent>();
        }
    }
}
