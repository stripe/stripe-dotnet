// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermScheduledFeeOptions : INestedOptions
    {
        /// <summary>
        /// A new list of the payments that Stripe hasn't billed yet. It replaces all unbilled
        /// payments. Payments that Stripe already billed can't change.
        /// </summary>
        [JsonProperty("bill_schedule")]
        [STJS.JsonPropertyName("bill_schedule")]
        public ContractUpdateActionUpdateTermScheduledFeeBillScheduleOptions BillSchedule { get; set; }

        /// <summary>
        /// A new service period.
        /// </summary>
        [JsonProperty("service_period")]
        [STJS.JsonPropertyName("service_period")]
        public ContractUpdateActionUpdateTermScheduledFeeServicePeriodOptions ServicePeriod { get; set; }
    }
}
