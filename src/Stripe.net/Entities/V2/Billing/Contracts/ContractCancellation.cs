// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractCancellation : StripeEntity<ContractCancellation>
    {
        /// <summary>
        /// Cancellation comment supplied by the user.
        /// </summary>
        [JsonProperty("comment")]
        [STJS.JsonPropertyName("comment")]
        public string Comment { get; set; }

        /// <summary>
        /// When cancellation takes effect.
        /// </summary>
        [JsonProperty("effective_at")]
        [STJS.JsonPropertyName("effective_at")]
        public ContractCancellationEffectiveAt EffectiveAt { get; set; }

        /// <summary>
        /// Feedback supplied by the user.
        /// One of: <c>customer_service</c>, <c>low_quality</c>, <c>missing_features</c>,
        /// <c>other</c>, <c>switched_service</c>, <c>too_complex</c>, <c>too_expensive</c>, or
        /// <c>unused</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("feedback")]
        [STJS.JsonPropertyName("feedback")]
        public string Feedback { get; set; }

        /// <summary>
        /// Why the contract was canceled or scheduled for cancellation.
        /// One of: <c>canceled_by_retention_policy</c>, or <c>cancellation_requested</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// When cancellation was requested.
        /// </summary>
        [JsonProperty("requested_at")]
        [STJS.JsonPropertyName("requested_at")]
        public ContractCancellationRequestedAt RequestedAt { get; set; }
    }
}
