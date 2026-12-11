// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceAssetAndroidApk : StripeEntity<DeviceAssetAndroidApk>
    {
        /// <summary>
        /// Package name of this Android APK.
        /// </summary>
        [JsonProperty("package_name")]
        [STJS.JsonPropertyName("package_name")]
        public string PackageName { get; set; }
    }
}
