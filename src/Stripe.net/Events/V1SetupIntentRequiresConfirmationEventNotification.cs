// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a SetupIntent has a payment method attached and awaits confirmation.
    /// </summary>
    public class V1SetupIntentRequiresConfirmationEventNotification : V2.Core.EventNotification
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
        public Task<SetupIntent> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<SetupIntent>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public SetupIntent FetchRelatedObject()
        {
            return this.FetchRelatedObject<SetupIntent>(this.RelatedObject);
        }

        public V1SetupIntentRequiresConfirmationEvent FetchEvent()
        {
            return this.FetchEvent<V1SetupIntentRequiresConfirmationEvent>();
        }

        public Task<V1SetupIntentRequiresConfirmationEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SetupIntentRequiresConfirmationEvent>();
        }
    }
}
