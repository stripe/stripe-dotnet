// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractCreateBillingCycleAnchorOptions : INestedOptions
    {
        /// <summary>
        /// Calendar values for the anchor, for example <c>{day_of_month: 1}</c> to bill on the
        /// first day of each month. Required when <c>type</c> is <c>config</c>.
        /// </summary>
        [JsonProperty("config")]
        [STJS.JsonPropertyName("config")]
        public ContractCreateBillingCycleAnchorConfigOptions Config { get; set; }

        /// <summary>
        /// The exact anchor time. It must be within one billing interval of the contract's start.
        /// Required when <c>type</c> is <c>timestamp</c>.
        /// </summary>
        [JsonProperty("timestamp")]
        [STJS.JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// How you set the anchor: <c>timestamp</c> for an exact time, or <c>config</c> for
        /// calendar values.
        /// One of: <c>config</c>, or <c>timestamp</c>.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
