// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanUninstallDeployStatus : StripeEntity<DeployPlanUninstallDeployStatus>
    {
        /// <summary>
        /// Device asset id this status associated to.
        /// </summary>
        [JsonProperty("device_asset")]
        [STJS.JsonPropertyName("device_asset")]
        public string DeviceAsset { get; set; }

        [JsonProperty("progress")]
        [STJS.JsonPropertyName("progress")]
        public DeployPlanUninstallDeployStatusProgress Progress { get; set; }
    }
}
