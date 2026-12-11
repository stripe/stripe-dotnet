// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermPricingOverrideEndsAtOptions : INestedOptions
    {
        /// <summary>
        /// The end time. The term stops immediately before this time. Required when <c>type</c> is
        /// <c>timestamp</c>.
        /// </summary>
        [JsonProperty("timestamp")]
        [STJS.JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// How to set the end time. Use <c>timestamp</c> to end at a specific time, <c>now</c> to
        /// end at the current time, or <c>never</c> for no end date.
        /// One of: <c>never</c>, <c>now</c>, or <c>timestamp</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
