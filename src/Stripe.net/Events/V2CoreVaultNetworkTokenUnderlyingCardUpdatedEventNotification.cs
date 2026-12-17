// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when the details for the card backing a network token, such as its last four
    /// digits, expiration date, or Payment Account Reference, are updated.
    /// </summary>
    public class V2CoreVaultNetworkTokenUnderlyingCardUpdatedEventNotification : V2.Core.EventNotification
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
        public Task<V2.Core.Vault.NetworkToken> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<V2.Core.Vault.NetworkToken>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public V2.Core.Vault.NetworkToken FetchRelatedObject()
        {
            return this.FetchRelatedObject<V2.Core.Vault.NetworkToken>(this.RelatedObject);
        }

        public V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent FetchEvent()
        {
            return this.FetchEvent<V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent>();
        }

        public Task<V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2CoreVaultNetworkTokenUnderlyingCardUpdatedEvent>();
        }
    }
}
