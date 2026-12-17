// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever the requirements or future requirements on a connected account change.
    /// </summary>
    public class V1AccountRequirementsChangedEventNotification : V2.Core.EventNotification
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

        public V1AccountRequirementsChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1AccountRequirementsChangedEvent>();
        }

        public Task<V1AccountRequirementsChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1AccountRequirementsChangedEvent>();
        }
    }
}
