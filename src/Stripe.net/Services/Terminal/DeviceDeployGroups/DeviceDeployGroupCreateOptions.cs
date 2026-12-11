// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceDeployGroupCreateOptions : BaseOptions
    {
        /// <summary>
        /// List of compatible device types for this device deploy group.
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
        /// Whether or not this is the default device deploy group.
        /// </summary>
        [JsonProperty("is_default")]
        [STJS.JsonPropertyName("is_default")]
        public bool? IsDefault { get; set; }

        /// <summary>
        /// Name of the device deploy group.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
