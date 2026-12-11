// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetAndroidApkOptions : INestedOptions
    {
        /// <summary>
        /// The app's Android application ID. Must contain at least two dot-separated segments, each
        /// starting with an ASCII letter and containing only ASCII letters, digits, or underscores.
        /// Must be 95 characters or fewer.
        /// </summary>
        [JsonProperty("package_name")]
        [STJS.JsonPropertyName("package_name")]
        public string PackageName { get; set; }
    }
}
