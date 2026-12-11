// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractCollectionStatusTransitions : StripeEntity<ContractCollectionStatusTransitions>
    {
        /// <summary>
        /// Time at which <c>collection_status</c> last changed to <c>blocked</c>, meaning that
        /// Stripe couldn't finalize an invoice, so payment collection required a manual action.
        /// </summary>
        [JsonProperty("blocked_at")]
        [STJS.JsonPropertyName("blocked_at")]
        public DateTime? BlockedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which <c>collection_status</c> last changed to <c>current</c>, meaning that the
        /// customer paid all invoices that were due.
        /// </summary>
        [JsonProperty("current_at")]
        [STJS.JsonPropertyName("current_at")]
        public DateTime? CurrentAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which <c>collection_status</c> last changed to <c>past_due</c>, meaning that an
        /// invoice remained unpaid after a failed payment attempt or after its due date.
        /// </summary>
        [JsonProperty("past_due_at")]
        [STJS.JsonPropertyName("past_due_at")]
        public DateTime? PastDueAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which <c>collection_status</c> last changed to <c>unpaid</c>, meaning that all
        /// attempts to collect an invoice failed.
        /// </summary>
        [JsonProperty("unpaid_at")]
        [STJS.JsonPropertyName("unpaid_at")]
        public DateTime? UnpaidAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
