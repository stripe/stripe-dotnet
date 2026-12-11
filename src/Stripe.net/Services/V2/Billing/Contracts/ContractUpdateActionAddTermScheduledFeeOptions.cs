// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermScheduledFeeOptions : INestedOptions
    {
        /// <summary>
        /// The payments of the fee, with the amount and bill time of each.
        /// </summary>
        [JsonProperty("bill_schedule")]
        [STJS.JsonPropertyName("bill_schedule")]
        public ContractUpdateActionAddTermScheduledFeeBillScheduleOptions BillSchedule { get; set; }

        /// <summary>
        /// The ID of the product to bill, for example <c>prod_123</c>. You can't change the product
        /// after you create the term.
        /// </summary>
        [JsonProperty("product")]
        [STJS.JsonPropertyName("product")]
        public string Product { get; set; }

        /// <summary>
        /// The period that the fee pays for, for example the year of onboarding support that a
        /// setup fee covers. Stripe shows this period on the invoice and uses it for revenue
        /// recognition.
        /// </summary>
        [JsonProperty("service_period")]
        [STJS.JsonPropertyName("service_period")]
        public ContractUpdateActionAddTermScheduledFeeServicePeriodOptions ServicePeriod { get; set; }
    }
}
