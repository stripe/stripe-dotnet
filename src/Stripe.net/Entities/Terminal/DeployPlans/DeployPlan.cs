// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A DeployPlan includes deployment instructions and to-be-deployed assets for a given
    /// deploy group.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlan : StripeEntity<DeployPlan>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// List of activated rollout stages and device counts. For non-progressive plans,
        /// <c>rollout_percent</c> defaults to <c>100</c> and device counts default to <c>0</c>.
        /// <c>0</c> means the count is unavailable, not that no devices checked for or received
        /// updates. To see device counts by stage for your next deployment, create a new plan with
        /// progressive rollout.
        /// </summary>
        [JsonProperty("activated_rollout_stages")]
        [STJS.JsonPropertyName("activated_rollout_stages")]
        public List<DeployPlanActivatedRolloutStage> ActivatedRolloutStages { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Rollout state info.
        /// </summary>
        [JsonProperty("current_rollout_stage")]
        [STJS.JsonPropertyName("current_rollout_stage")]
        public DeployPlanCurrentRolloutStage CurrentRolloutStage { get; set; }

        /// <summary>
        /// Detailed explanation about changes brought by this deploy plan.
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
        /// The ID of DeviceDeployGroup this deploy plan points to.
        /// </summary>
        [JsonProperty("device_deploy_group")]
        [STJS.JsonPropertyName("device_deploy_group")]
        public string DeviceDeployGroup { get; set; }

        /// <summary>
        /// Aggregate installation status for each DeviceAssetVersion in this deploy plan. Defaults
        /// to an empty array when stats are unavailable.
        /// </summary>
        [JsonProperty("install_deploy_statuses")]
        [STJS.JsonPropertyName("install_deploy_statuses")]
        public List<DeployPlanInstallDeployStatus> InstallDeployStatuses { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Mandatory update configuration for a deploy plan.
        /// </summary>
        [JsonProperty("mandatory_update_configuration")]
        [STJS.JsonPropertyName("mandatory_update_configuration")]
        public DeployPlanMandatoryUpdateConfiguration MandatoryUpdateConfiguration { get; set; }

        /// <summary>
        /// Brief explanation about changes brought by this deploy plan.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Preferred device assets to use for the deployment.
        /// </summary>
        [JsonProperty("preferred_device_assets")]
        [STJS.JsonPropertyName("preferred_device_assets")]
        public DeployPlanPreferredDeviceAssets PreferredDeviceAssets { get; set; }

        /// <summary>
        /// List of stages in percentages which deploy plan should follow.
        /// </summary>
        [JsonProperty("rollout_percentages")]
        [STJS.JsonPropertyName("rollout_percentages")]
        public List<long> RolloutPercentages { get; set; }

        /// <summary>
        /// The current status of the deploy plan.
        /// One of: <c>active</c>, <c>canceled</c>, <c>completed</c>, <c>paused</c>, or
        /// <c>submitted</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Total device count affected by this deploy plan. Defaults to 0 when stats are
        /// unavailable.
        /// </summary>
        [JsonProperty("total_device_count")]
        [STJS.JsonPropertyName("total_device_count")]
        public long TotalDeviceCount { get; set; }

        /// <summary>
        /// Aggregate uninstallation status for each DeviceAsset in this deploy plan. Defaults to an
        /// empty array when stats are unavailable.
        /// </summary>
        [JsonProperty("uninstall_deploy_statuses")]
        [STJS.JsonPropertyName("uninstall_deploy_statuses")]
        public List<DeployPlanUninstallDeployStatus> UninstallDeployStatuses { get; set; }
    }
}
