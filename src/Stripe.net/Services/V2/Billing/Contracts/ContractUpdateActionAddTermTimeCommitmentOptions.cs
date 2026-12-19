// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermTimeCommitmentOptions : INestedOptions
    {
        /// <summary>
        /// When the commitment ends. Omission means no end.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionAddTermTimeCommitmentEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// Required when <c>type</c> is <c>notice_period</c>.
        /// </summary>
        [JsonProperty("notice_period")]
        [STJS.JsonPropertyName("notice_period")]
        public ContractUpdateActionAddTermTimeCommitmentNoticePeriodOptions NoticePeriod { get; set; }

        /// <summary>
        /// Required when <c>type</c> is <c>recurring_interval</c>.
        /// </summary>
        [JsonProperty("recurring_interval")]
        [STJS.JsonPropertyName("recurring_interval")]
        public ContractUpdateActionAddTermTimeCommitmentRecurringIntervalOptions RecurringInterval { get; set; }

        /// <summary>
        /// When the commitment starts.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionAddTermTimeCommitmentStartsAtOptions StartsAt { get; set; }

        /// <summary>
        /// The type of cancellation restriction to impose.
        /// One of: <c>billing_period</c>, <c>full_term</c>, <c>notice_period</c>, or
        /// <c>recurring_interval</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
