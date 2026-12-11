// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractBillingSettingsInvoiceTimeUntilDue : StripeEntity<ContractBillingSettingsInvoiceTimeUntilDue>
    {
        /// <summary>
        /// The unit of time: <c>day</c>, <c>week</c>, <c>month</c>, or <c>year</c>.
        /// One of: <c>day</c>, <c>month</c>, <c>week</c>, or <c>year</c>.
        /// </summary>
        [JsonProperty("interval")]
        [STJS.JsonPropertyName("interval")]
        public string Interval { get; set; }

        /// <summary>
        /// The number of units. For example, <c>30</c> with an <c>interval</c> of <c>day</c> is 30
        /// days.
        /// </summary>
        [JsonProperty("interval_count")]
        [STJS.JsonPropertyName("interval_count")]
        public long IntervalCount { get; set; }
    }
}
