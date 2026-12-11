// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a PaymentIntent needs its authorization renewed before it can be
    /// captured.
    /// </summary>
    public class V1PaymentIntentRequiresReauthorizationEventNotification : V2.Core.EventNotification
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
        public Task<PaymentIntent> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<PaymentIntent>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public PaymentIntent FetchRelatedObject()
        {
            return this.FetchRelatedObject<PaymentIntent>(this.RelatedObject);
        }

        public V1PaymentIntentRequiresReauthorizationEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentIntentRequiresReauthorizationEvent>();
        }

        public Task<V1PaymentIntentRequiresReauthorizationEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentIntentRequiresReauthorizationEvent>();
        }
    }
}
