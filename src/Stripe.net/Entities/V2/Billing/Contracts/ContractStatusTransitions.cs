// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractStatusTransitions : StripeEntity<ContractStatusTransitions>
    {
        /// <summary>
        /// Time at which the contract was activated and started billing. Empty while the contract
        /// is a <c>draft</c>.
        /// </summary>
        [JsonProperty("activated_at")]
        [STJS.JsonPropertyName("activated_at")]
        public DateTime? ActivatedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which the contract was canceled. Empty if the contract isn't canceled.
        /// </summary>
        [JsonProperty("canceled_at")]
        [STJS.JsonPropertyName("canceled_at")]
        public DateTime? CanceledAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which the contract ended because nothing was left to bill. Empty if the contract
        /// hasn't ended.
        /// </summary>
        [JsonProperty("ended_at")]
        [STJS.JsonPropertyName("ended_at")]
        public DateTime? EndedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
