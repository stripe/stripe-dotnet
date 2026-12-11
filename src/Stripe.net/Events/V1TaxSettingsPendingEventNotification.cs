// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever tax settings become pending.
    /// </summary>
    public class V1TaxSettingsPendingEventNotification : V2.Core.EventNotification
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

        public V1TaxSettingsPendingEvent FetchEvent()
        {
            return this.FetchEvent<V1TaxSettingsPendingEvent>();
        }

        public Task<V1TaxSettingsPendingEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1TaxSettingsPendingEvent>();
        }
    }
}
