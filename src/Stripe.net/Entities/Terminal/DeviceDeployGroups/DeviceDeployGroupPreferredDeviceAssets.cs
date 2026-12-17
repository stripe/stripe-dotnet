// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceDeployGroupPreferredDeviceAssets : StripeEntity<DeviceDeployGroupPreferredDeviceAssets>
    {
        /// <summary>
        /// Preferred Android APK device assets.
        /// </summary>
        [JsonProperty("android_apk")]
        [STJS.JsonPropertyName("android_apk")]
        public DeviceDeployGroupPreferredDeviceAssetsAndroidApk AndroidApk { get; set; }
    }
}
