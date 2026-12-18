// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetVersionListOptions : ListOptions
    {
        /// <summary>
        /// ID of this object's DeviceAsset.
        /// </summary>
        [JsonProperty("device_asset")]
        [STJS.JsonPropertyName("device_asset")]
        public string DeviceAsset { get; set; }
    }
}
