// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermScheduledFeeBillSchedule : StripeEntity<ContractTermScheduledFeeBillSchedule>
    {
        /// <summary>
        /// The payments, with the amount and bill time of each. Payments that Stripe already billed
        /// stay in the list.
        /// </summary>
        [JsonProperty("custom")]
        [STJS.JsonPropertyName("custom")]
        public List<ContractTermScheduledFeeBillScheduleCustom> Custom { get; set; }

        /// <summary>
        /// The kind of schedule. With <c>custom</c>, each payment is listed in <c>custom</c>.
        /// One of: <c>custom</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
