// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a refund requires additional action to complete.
    /// </summary>
    public class V1RefundRequiresActionEventNotification : V2.Core.EventNotification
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
        public Task<Refund> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Refund>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Refund FetchRelatedObject()
        {
            return this.FetchRelatedObject<Refund>(this.RelatedObject);
        }

        public V1RefundRequiresActionEvent FetchEvent()
        {
            return this.FetchEvent<V1RefundRequiresActionEvent>();
        }

        public Task<V1RefundRequiresActionEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1RefundRequiresActionEvent>();
        }
    }
}
