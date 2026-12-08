// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when an outbound route is created.
    /// </summary>
    public class V2CoreVaultOutboundRouteCreatedEventNotification : V2.Core.EventNotification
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
        public Task<V2.Core.Vault.OutboundRoute> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<V2.Core.Vault.OutboundRoute>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public V2.Core.Vault.OutboundRoute FetchRelatedObject()
        {
            return this.FetchRelatedObject<V2.Core.Vault.OutboundRoute>(this.RelatedObject);
        }

        public V2CoreVaultOutboundRouteCreatedEvent FetchEvent()
        {
            return this.FetchEvent<V2CoreVaultOutboundRouteCreatedEvent>();
        }

        public Task<V2CoreVaultOutboundRouteCreatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2CoreVaultOutboundRouteCreatedEvent>();
        }
    }
}
