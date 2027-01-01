// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when cancellation of a Contract is scheduled or rescheduled for a future
    /// timestamp. Not emitted for immediate cancellation, failed scheduling, or <c>draft</c>
    /// Contracts.
    /// </summary>
    public class V2BillingContractCancellationScheduledEventNotification : V2.Core.EventNotification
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
        public Task<V2.Billing.Contract> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<V2.Billing.Contract>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public V2.Billing.Contract FetchRelatedObject()
        {
            return this.FetchRelatedObject<V2.Billing.Contract>(this.RelatedObject);
        }

        public V2BillingContractCancellationScheduledEvent FetchEvent()
        {
            return this.FetchEvent<V2BillingContractCancellationScheduledEvent>();
        }

        public Task<V2BillingContractCancellationScheduledEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2BillingContractCancellationScheduledEvent>();
        }
    }
}
