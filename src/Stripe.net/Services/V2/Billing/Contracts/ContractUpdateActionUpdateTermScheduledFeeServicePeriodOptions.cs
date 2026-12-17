// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermScheduledFeeServicePeriodOptions : INestedOptions
    {
        /// <summary>
        /// The exclusive end of the service period. Must be after <c>starts_at</c>.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public ContractUpdateActionUpdateTermScheduledFeeServicePeriodEndsAtOptions EndsAt { get; set; }

        /// <summary>
        /// The inclusive start of the service period.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public ContractUpdateActionUpdateTermScheduledFeeServicePeriodStartsAtOptions StartsAt { get; set; }
    }
}
