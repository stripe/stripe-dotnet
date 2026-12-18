// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanMandatoryUpdateConfiguration : StripeEntity<DeployPlanMandatoryUpdateConfiguration>
    {
        /// <summary>
        /// Configuration for updates that become mandatory at a specified future time.
        /// </summary>
        [JsonProperty("deferred")]
        [STJS.JsonPropertyName("deferred")]
        public DeployPlanMandatoryUpdateConfigurationDeferred Deferred { get; set; }

        /// <summary>
        /// Configuration for updates that become mandatory immediately.
        /// </summary>
        [JsonProperty("immediate")]
        [STJS.JsonPropertyName("immediate")]
        public Dictionary<string, object> Immediate { get; set; }

        /// <summary>
        /// Configuration for updates that never become mandatory.
        /// </summary>
        [JsonProperty("never")]
        [STJS.JsonPropertyName("never")]
        public Dictionary<string, object> Never { get; set; }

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
