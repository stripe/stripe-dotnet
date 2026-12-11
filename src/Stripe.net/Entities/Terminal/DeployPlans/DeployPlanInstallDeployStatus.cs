// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanInstallDeployStatus : StripeEntity<DeployPlanInstallDeployStatus>
    {
        /// <summary>
        /// Device asset version id this status associated to.
        /// </summary>
        [JsonProperty("device_asset_version")]
        [STJS.JsonPropertyName("device_asset_version")]
        public string DeviceAssetVersion { get; set; }

        [JsonProperty("progress")]
        [STJS.JsonPropertyName("progress")]
        public DeployPlanInstallDeployStatusProgress Progress { get; set; }
    }
}
