// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceDeployGroupPreferredDeviceAssetsAndroidApk : StripeEntity<DeviceDeployGroupPreferredDeviceAssetsAndroidApk>
    {
        /// <summary>
        /// ID of the DeviceAsset for the app that launches automatically when the device starts.
        /// </summary>
        [JsonProperty("default_launch_app")]
        [STJS.JsonPropertyName("default_launch_app")]
        public string DefaultLaunchApp { get; set; }
    }
}
