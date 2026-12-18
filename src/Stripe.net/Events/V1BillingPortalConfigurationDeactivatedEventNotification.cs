// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a billing portal configuration is deactivated.
    /// </summary>
    public class V1BillingPortalConfigurationDeactivatedEventNotification : V2.Core.EventNotification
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
        public Task<BillingPortal.Configuration> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<BillingPortal.Configuration>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public BillingPortal.Configuration FetchRelatedObject()
        {
            return this.FetchRelatedObject<BillingPortal.Configuration>(this.RelatedObject);
        }

        public V1BillingPortalConfigurationDeactivatedEvent FetchEvent()
        {
            return this.FetchEvent<V1BillingPortalConfigurationDeactivatedEvent>();
        }

        public Task<V1BillingPortalConfigurationDeactivatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1BillingPortalConfigurationDeactivatedEvent>();
        }
    }
}
