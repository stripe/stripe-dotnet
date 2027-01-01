// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.V2;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when a Contract Term's <c>recurring_interval</c> or <c>billing_period</c> time
    /// commitment enters a new commitment period. Not emitted at initial, final, or historical
    /// boundaries, or for <c>draft</c> Contracts.
    /// </summary>
    public class V2BillingContractTermTimeCommitmentRenewedEventNotification : V2.Core.EventNotification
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
        public Task<V2.Billing.ContractTerm> FetchRelatedObjectAsync()
        {
            return this.FetchRelatedObjectAsync<V2.Billing.ContractTerm>(this.RelatedObject);
        }

        /// <summary>
        /// Retrieves the related object from the API. Make an API request on every call.
        /// </summary>
        public V2.Billing.ContractTerm FetchRelatedObject()
        {
            return this.FetchRelatedObject<V2.Billing.ContractTerm>(this.RelatedObject);
        }

        public V2BillingContractTermTimeCommitmentRenewedEvent FetchEvent()
        {
            return this.FetchEvent<V2BillingContractTermTimeCommitmentRenewedEvent>();
        }

        public Task<V2BillingContractTermTimeCommitmentRenewedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2BillingContractTermTimeCommitmentRenewedEvent>();
        }
    }
}
