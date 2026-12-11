// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever tax settings become active.
    /// </summary>
    public class V1TaxSettingsActiveEventNotification : V2.Core.EventNotification
    {
        /// <summary>
        /// Object containing the reference to API resource relevant to the event.
        /// </summary>
        [JsonProperty("related_object")]
        [STJS.JsonPropertyName("related_object")]
        public V2.Core.EventNotificationRelatedSingletonObject RelatedObject { get; set; }

        /// <summary>
        /// Asynchronously retrieves the related object from the API. Make an API request on every
        /// call.
        /// </summary>
        public Task<Tax.Settings> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Tax.Settings>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Tax.Settings FetchRelatedObject()
        {
            return this.FetchRelatedObject<Tax.Settings>(this.RelatedObject);
        }

        public V1TaxSettingsActiveEvent FetchEvent()
        {
            return this.FetchEvent<V1TaxSettingsActiveEvent>();
        }

        public Task<V1TaxSettingsActiveEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1TaxSettingsActiveEvent>();
        }
    }
}
