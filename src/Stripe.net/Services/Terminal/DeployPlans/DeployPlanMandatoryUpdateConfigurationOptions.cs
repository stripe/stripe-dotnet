// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeployPlanMandatoryUpdateConfigurationOptions : INestedOptions
    {
        /// <summary>
        /// Configuration for updates that become mandatory at a specified future time.
        /// </summary>
        [JsonProperty("deferred")]
        [STJS.JsonPropertyName("deferred")]
        public DeployPlanMandatoryUpdateConfigurationDeferredOptions Deferred { get; set; }

        /// <summary>
        /// Configuration for updates that become mandatory immediately.
        /// </summary>
        [JsonProperty("immediate")]
        [STJS.JsonPropertyName("immediate")]
        public DeployPlanMandatoryUpdateConfigurationImmediateOptions Immediate { get; set; }

        /// <summary>
        /// Configuration for updates that never become mandatory.
        /// </summary>
        [JsonProperty("never")]
        [STJS.JsonPropertyName("never")]
        public DeployPlanMandatoryUpdateConfigurationNeverOptions Never { get; set; }

        /// <summary>
        /// The type of mandatory update configuration.
        /// One of: <c>deferred</c>, <c>immediate</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
