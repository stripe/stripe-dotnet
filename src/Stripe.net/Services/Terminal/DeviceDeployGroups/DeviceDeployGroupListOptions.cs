// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceDeployGroupListOptions : ListOptions
    {
        /// <summary>
        /// Device type that maps to a deploy group.
        /// One of: <c>stripe_s700</c>, <c>stripe_s700_devkit</c>, <c>stripe_s710</c>,
        /// <c>stripe_s710_devkit</c>, <c>stripe_t600</c>, <c>stripe_t600_devkit</c>,
        /// <c>verifone_ux700</c>, <c>verifone_ux700_devkit</c>, <c>verifone_v660p</c>, or
        /// <c>verifone_v660p_devkit</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("device_type")]
        [STJS.JsonPropertyName("device_type")]
        public string DeviceType { get; set; }

        /// <summary>
        /// Whether or not to return default device deploy groups.
        /// </summary>
        [JsonProperty("is_default")]
        [STJS.JsonPropertyName("is_default")]
        public bool? IsDefault { get; set; }
    }
}
