// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when an entitlement is added to a customer's active entitlement summary.
    /// </summary>
    public class V1EntitlementsActiveEntitlementSummaryEntitlementAddedEventNotification : V2.Core.EventNotification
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
        public Task<Customer> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Customer>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Customer FetchRelatedObject()
        {
            return this.FetchRelatedObject<Customer>(this.RelatedObject);
        }

        public V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent FetchEvent()
        {
            return this.FetchEvent<V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent>();
        }

        public Task<V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1EntitlementsActiveEntitlementSummaryEntitlementAddedEvent>();
        }
    }
}
