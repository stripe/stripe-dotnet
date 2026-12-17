// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeployPlanAdvanceOptions : BaseOptions
    {
        /// <summary>
        /// Rollout percentage to which the deploy plan should advance.
        /// </summary>
        [JsonProperty("target_rollout_percentage")]
        [STJS.JsonPropertyName("target_rollout_percentage")]
        public long? TargetRolloutPercentage { get; set; }
    }
}
