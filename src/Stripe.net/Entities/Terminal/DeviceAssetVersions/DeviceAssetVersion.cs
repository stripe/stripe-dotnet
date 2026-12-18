// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A DeviceAssetVersion defines a unique version of a DeviceAsset.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceAssetVersion : StripeEntity<DeviceAssetVersion>, IHasId, IHasObject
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

        [JsonProperty("android_apk")]
        [STJS.JsonPropertyName("android_apk")]
        public DeviceAssetVersionAndroidApk AndroidApk { get; set; }

        /// <summary>
        /// List of compatible device types for this object.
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
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// ID of this object's DeviceAsset.
        /// </summary>
        [JsonProperty("device_asset")]
        [STJS.JsonPropertyName("device_asset")]
        public string DeviceAsset { get; set; }

        /// <summary>
        /// ID of the File containing the APK used to create this DeviceAssetVersion.
        /// </summary>
        [JsonProperty("file")]
        [STJS.JsonPropertyName("file")]
        public string File { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The status of this device asset version.
        /// One of: <c>approved</c>, <c>archived</c>, <c>awaiting_review</c>, or <c>rejected</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// The asset type of the File object used when creating this object.
        /// One of: <c>android_apk</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
