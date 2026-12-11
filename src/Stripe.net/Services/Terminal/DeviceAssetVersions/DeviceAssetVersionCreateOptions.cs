// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetVersionCreateOptions : BaseOptions
    {
        /// <summary>
        /// Field that contains app review related data.
        /// </summary>
        [JsonProperty("app_review")]
        [STJS.JsonPropertyName("app_review")]
        public DeviceAssetVersionAppReviewOptions AppReview { get; set; }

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
        /// ID of this object's DeviceAsset.
        /// </summary>
        [JsonProperty("device_asset")]
        [STJS.JsonPropertyName("device_asset")]
        public string DeviceAsset { get; set; }

        /// <summary>
        /// ID of File object used to create this object.
        /// </summary>
        [JsonProperty("file")]
        [STJS.JsonPropertyName("file")]
        public string File { get; set; }
    }
}
