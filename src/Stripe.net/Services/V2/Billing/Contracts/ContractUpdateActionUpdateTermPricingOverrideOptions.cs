// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermPricingOverrideOptions : INestedOptions
    {
        /// <summary>
        /// A new end time. For example, use <c>{type: "now"}</c> to end a pricing override term
        /// early, or <c>{type: "never"}</c> to remove its end date.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionUpdateTermPricingOverrideEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// A new start time: <c>now</c> or <c>timestamp</c>. You can change it only before the
        /// override starts.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionUpdateTermPricingOverrideStartsAtOptions StartsAt { get; set; }
    }
}
