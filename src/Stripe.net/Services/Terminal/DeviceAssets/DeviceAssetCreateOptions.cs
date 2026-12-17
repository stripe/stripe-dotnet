// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetCreateOptions : BaseOptions
    {
        /// <summary>
        /// Metadata about the DeviceAsset if the type is android_apk.
        /// </summary>
        [JsonProperty("android_apk")]
        [STJS.JsonPropertyName("android_apk")]
        public DeviceAssetAndroidApkOptions AndroidApk { get; set; }

        /// <summary>
        /// Name of this DeviceAsset.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Type of this DeviceAsset.
        /// One of: <c>android_apk</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
