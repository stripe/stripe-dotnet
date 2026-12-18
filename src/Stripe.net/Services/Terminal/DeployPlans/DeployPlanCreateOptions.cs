// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeployPlanCreateOptions : BaseOptions
    {
        /// <summary>
        /// Detailed explanation about changes introduced in the deploy plan.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// A list of IDs of DeviceAssetVersion objects to install.
        /// </summary>
        [JsonProperty("device_asset_versions_to_install")]
        [STJS.JsonPropertyName("device_asset_versions_to_install")]
        public List<string> DeviceAssetVersionsToInstall { get; set; }

        /// <summary>
        /// A list of IDs of DeviceAsset objects to uninstall. Any version of this asset will be
        /// uninstalled.
        /// </summary>
        [JsonProperty("device_assets_to_uninstall")]
        [STJS.JsonPropertyName("device_assets_to_uninstall")]
        public List<string> DeviceAssetsToUninstall { get; set; }

        /// <summary>
        /// The ID of DeviceDeployGroup to deploy asset versions to.
        /// </summary>
        [JsonProperty("device_deploy_group")]
        [STJS.JsonPropertyName("device_deploy_group")]
        public string DeviceDeployGroup { get; set; }

        /// <summary>
        /// An object representing when updates should be enforced. Set <c>type</c> to
        /// <c>immediate</c>, <c>deferred</c>, or <c>never</c>.
        /// </summary>
        [JsonProperty("mandatory_update_configuration")]
        [STJS.JsonPropertyName("mandatory_update_configuration")]
        public DeployPlanMandatoryUpdateConfigurationOptions MandatoryUpdateConfiguration { get; set; }

        /// <summary>
        /// Brief explanation about changes introduced in the deploy plan.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Preferred device assets to use for the deployment.
        /// </summary>
        [JsonProperty("preferred_device_assets")]
        [STJS.JsonPropertyName("preferred_device_assets")]
        public DeployPlanPreferredDeviceAssetsOptions PreferredDeviceAssets { get; set; }

        /// <summary>
        /// Percentages that deploy plan should go through during rollout.
        /// </summary>
        [JsonProperty("rollout_percentages")]
        [STJS.JsonPropertyName("rollout_percentages")]
        public List<long?> RolloutPercentages { get; set; }
    }
}
