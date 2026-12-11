// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermScheduledFeeBillScheduleCustomBillAtOptions : INestedOptions
    {
        /// <summary>
        /// The timestamp at which the entry should be billed. Required if <c>type</c> is
        /// <c>timestamp</c>.
        /// </summary>
        [JsonProperty("timestamp")]
        [STJS.JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// How to set the bill time. Use <c>now</c> to bill at the current time, or
        /// <c>timestamp</c> to bill at a specific time.
        /// One of: <c>now</c>, or <c>timestamp</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
