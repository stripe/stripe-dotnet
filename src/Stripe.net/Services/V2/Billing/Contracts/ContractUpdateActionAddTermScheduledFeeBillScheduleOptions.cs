// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermScheduledFeeBillScheduleOptions : INestedOptions
    {
        /// <summary>
        /// The payments, from 1 to 10. Each payment has an amount and a bill time.
        /// </summary>
        [JsonProperty("custom")]
        [STJS.JsonPropertyName("custom")]
        public List<ContractUpdateActionAddTermScheduledFeeBillScheduleCustomOptions> Custom { get; set; }

        /// <summary>
        /// The kind of schedule. Use <c>custom</c> and list each payment in <c>custom</c>.
        /// One of: <c>custom</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
