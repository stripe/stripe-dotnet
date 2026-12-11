// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a payment method's allow_redisplay value changes.
    /// </summary>
    public class V1PaymentMethodAllowRedisplayChangedEventNotification : V2.Core.EventNotification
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
        public Task<PaymentMethod> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<PaymentMethod>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public PaymentMethod FetchRelatedObject()
        {
            return this.FetchRelatedObject<PaymentMethod>(this.RelatedObject);
        }

        public V1PaymentMethodAllowRedisplayChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentMethodAllowRedisplayChangedEvent>();
        }

        public Task<V1PaymentMethodAllowRedisplayChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentMethodAllowRedisplayChangedEvent>();
        }
    }
}
