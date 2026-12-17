// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever an account's terms of service acceptance changes.
    /// </summary>
    public class V1AccountTosAcceptanceChangedEventNotification : V2.Core.EventNotification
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
        public Task<Account> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Account>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Account FetchRelatedObject()
        {
            return this.FetchRelatedObject<Account>(this.RelatedObject);
        }

        public V1AccountTosAcceptanceChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountTosAcceptanceChangedEvent>();
        }

        public Task<V1AccountTosAcceptanceChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountTosAcceptanceChangedEvent>();
        }
    }
}
