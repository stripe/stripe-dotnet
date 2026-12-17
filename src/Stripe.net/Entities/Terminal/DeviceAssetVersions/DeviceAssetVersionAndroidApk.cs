// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceAssetVersionAndroidApk : StripeEntity<DeviceAssetVersionAndroidApk>
    {
        [JsonProperty("app_review")]
        [STJS.JsonPropertyName("app_review")]
        public DeviceAssetVersionAndroidApkAppReview AppReview { get; set; }

        /// <summary>
        /// Positive integer used to determine whether one version is more recent than another, with
        /// higher numbers indicating more recent versions.
        /// </summary>
        [JsonProperty("version_code")]
        [STJS.JsonPropertyName("version_code")]
        public long? VersionCode { get; set; }

        /// <summary>
        /// String version number shown to users.
        /// </summary>
        [JsonProperty("version_name")]
        [STJS.JsonPropertyName("version_name")]
        public string VersionName { get; set; }
    }
}
