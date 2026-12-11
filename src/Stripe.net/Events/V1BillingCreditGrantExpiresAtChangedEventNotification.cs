// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs whenever a billing credit grant's expiration date changes.
    /// </summary>
    public class V1BillingCreditGrantExpiresAtChangedEventNotification : V2.Core.EventNotification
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
        public Task<Billing.CreditGrant> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<Billing.CreditGrant>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public Billing.CreditGrant FetchRelatedObject()
        {
            return this.FetchRelatedObject<Billing.CreditGrant>(this.RelatedObject);
        }

        public V1BillingCreditGrantExpiresAtChangedEvent FetchEvent()
        {
            return this.FetchEvent<V1BillingCreditGrantExpiresAtChangedEvent>();
        }

        public Task<V1BillingCreditGrantExpiresAtChangedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1BillingCreditGrantExpiresAtChangedEvent>();
        }
    }
}
