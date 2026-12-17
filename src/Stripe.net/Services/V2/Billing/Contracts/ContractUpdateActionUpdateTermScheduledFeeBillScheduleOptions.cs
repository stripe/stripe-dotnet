// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermScheduledFeeBillScheduleOptions : INestedOptions
    {
        /// <summary>
        /// Up to 10 payments that replace all unbilled payments. Payments that Stripe already
        /// billed stay unchanged. To cancel all unbilled payments, send an empty list.
        /// </summary>
        [JsonProperty("custom")]
        [STJS.JsonPropertyName("custom")]
        public List<ContractUpdateActionUpdateTermScheduledFeeBillScheduleCustomOptions> Custom { get; set; }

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
