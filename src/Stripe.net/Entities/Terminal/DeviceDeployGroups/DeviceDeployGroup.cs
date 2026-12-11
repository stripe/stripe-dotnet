// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A device deploy group represents the deployable device assets for a set of readers with
    /// the same device type at a particular location.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceDeployGroup : StripeEntity<DeviceDeployGroup>, IHasId, IHasObject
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
        /// List of compatible device types for this deploy group.
        /// One of: <c>stripe_s700</c>, <c>stripe_s700_devkit</c>, <c>stripe_s710</c>,
        /// <c>stripe_s710_devkit</c>, <c>stripe_t600</c>, <c>stripe_t600_devkit</c>,
        /// <c>verifone_ux700</c>, <c>verifone_ux700_devkit</c>, <c>verifone_v660p</c>, or
        /// <c>verifone_v660p_devkit</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("compatible_device_types")]
        [STJS.JsonPropertyName("compatible_device_types")]
        public List<string> CompatibleDeviceTypes { get; set; }

        /// <summary>
        /// Number of devices served assets from this device deploy group within the last 24 hours.
        /// </summary>
        [JsonProperty("connected_devices_last_24_hours_count")]
        [STJS.JsonPropertyName("connected_devices_last_24_hours_count")]
        public long ConnectedDevicesLast24HoursCount { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        #region Expandable CurrentDeviceAssetVersions

        /// <summary>
        /// (IDs of the CurrentDeviceAssetVersions)
        /// A list of device asset versions currently in this device deploy group.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<string> CurrentDeviceAssetVersionIds
        {
            get => this.InternalCurrentDeviceAssetVersions?.Select((x) => x.Id).ToList();
            set => this.InternalCurrentDeviceAssetVersions = SetExpandableArrayIds<DeviceAssetVersion>(value);
        }

        /// <summary>
        /// (Expanded)
        /// A list of device asset versions currently in this device deploy group.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<DeviceAssetVersion> CurrentDeviceAssetVersions
        {
            get => this.InternalCurrentDeviceAssetVersions?.Select((x) => x.ExpandedObject).ToList();
            set => this.InternalCurrentDeviceAssetVersions = SetExpandableArrayObjects(value);
        }

        [JsonProperty("current_device_asset_versions", ItemConverterType = typeof(ExpandableFieldConverter<DeviceAssetVersion>))]
        [STJS.JsonPropertyName("current_device_asset_versions")]
        internal List<ExpandableField<DeviceAssetVersion>> InternalCurrentDeviceAssetVersions { get; set; }
        #endregion

        /// <summary>
        /// Whether this object is deleted or not.
        /// </summary>
        [JsonProperty("deleted", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("deleted")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public bool? Deleted { get; set; }

        /// <summary>
        /// Whether or not this is the default device deploy group.
        /// </summary>
        [JsonProperty("is_default")]
        [STJS.JsonPropertyName("is_default")]
        public bool IsDefault { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Name of this device deploy group.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Preferred device assets to use for the deployment.
        /// </summary>
        [JsonProperty("preferred_device_assets")]
        [STJS.JsonPropertyName("preferred_device_assets")]
        public DeviceDeployGroupPreferredDeviceAssets PreferredDeviceAssets { get; set; }

        /// <summary>
        /// Number of devices assigned to this device deploy group.
        /// </summary>
        [JsonProperty("total_device_count")]
        [STJS.JsonPropertyName("total_device_count")]
        public long TotalDeviceCount { get; set; }
    }
}
