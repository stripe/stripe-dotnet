// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when a Contract Term's time commitment starts. Also occurs when activation,
    /// addition, or an update makes the commitment effective, including extending an ended
    /// commitment beyond the current time. Not emitted for <c>draft</c> Contracts or
    /// commitments already ended at creation or activation.
    /// </summary>
    public class V2BillingContractTermTimeCommitmentStartedEvent : V2.Core.Event
    {
        /// <summary>
        /// Data for the v2.billing.contract_term.time_commitment_started event.
        /// </summary>
        [JsonProperty("data")]
        [STJS.JsonPropertyName("data")]
        public V2BillingContractTermTimeCommitmentStartedEventData Data { get; set; }

        /// <summary>
        /// Object containing the reference to API resource relevant to the event.
        /// </summary>
        [JsonProperty("related_object")]
        [STJS.JsonPropertyName("related_object")]
        public V2.Core.EventRelatedObject RelatedObject { get; set; }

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
    }
}
