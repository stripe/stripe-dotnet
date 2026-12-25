// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermTimeCommitmentOptions : INestedOptions
    {
        /// <summary>
        /// When the commitment ends. <c>null</c> means the commitment has no end.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionUpdateTermTimeCommitmentEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// Update the <c>notice_period</c> commitment.
        /// </summary>
        [JsonProperty("notice_period")]
        [STJS.JsonPropertyName("notice_period")]
        public ContractUpdateActionUpdateTermTimeCommitmentNoticePeriodOptions NoticePeriod { get; set; }

        /// <summary>
        /// Update the <c>recurring_interval</c> commitment.
        /// </summary>
        [JsonProperty("recurring_interval")]
        [STJS.JsonPropertyName("recurring_interval")]
        public ContractUpdateActionUpdateTermTimeCommitmentRecurringIntervalOptions RecurringInterval { get; set; }

        /// <summary>
        /// When the commitment starts.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionUpdateTermTimeCommitmentStartsAtOptions StartsAt { get; set; }
    }
}
