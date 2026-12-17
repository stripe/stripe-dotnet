// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractBillingCycleAnchor : StripeEntity<ContractBillingCycleAnchor>
    {
        /// <summary>
        /// The anchor time. Recurring prices bill at this time of day, on the same day of each
        /// interval. For example, a monthly price with an anchor on the 15th bills on the 15th of
        /// each month.
        /// </summary>
        [JsonProperty("timestamp")]
        [STJS.JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
