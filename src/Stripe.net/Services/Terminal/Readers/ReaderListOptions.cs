// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ReaderListOptions : ListOptions
    {
        /// <summary>
        /// Filters readers by deployment details.
        /// </summary>
        [JsonProperty("deployment_details")]
        [STJS.JsonPropertyName("deployment_details")]
        public ReaderDeploymentDetailsOptions DeploymentDetails { get; set; }

        /// <summary>
        /// Filters readers by device deploy group.
        /// </summary>
        [JsonProperty("device_deploy_group")]
        [STJS.JsonPropertyName("device_deploy_group")]
        public string DeviceDeployGroup { get; set; }

        /// <summary>
        /// Filters readers by device health.
        /// One of: <c>needs_attention</c>, <c>no_issues_detected</c>, or <c>unavailable</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("device_health")]
        [STJS.JsonPropertyName("device_health")]
        public string DeviceHealth { get; set; }

        /// <summary>
        /// Filters readers by a device health condition type.
        /// </summary>
        [JsonProperty("device_health_details")]
        [STJS.JsonPropertyName("device_health_details")]
        public ReaderDeviceHealthDetailsOptions DeviceHealthDetails { get; set; }

        /// <summary>
        /// Filters readers by device type.
        /// One of: <c>bbpos_chipper2x</c>, <c>bbpos_wisepad3</c>, <c>bbpos_wisepos_e</c>,
        /// <c>mobile_phone_reader</c>, <c>simulated_stripe_s700</c>, <c>simulated_stripe_s710</c>,
        /// <c>simulated_stripe_t600</c>, <c>simulated_verifone_m425</c>,
        /// <c>simulated_verifone_p630</c>, <c>simulated_verifone_ux700</c>,
        /// <c>simulated_verifone_v660p</c>, <c>simulated_wisepos_e</c>, <c>stripe_m2</c>,
        /// <c>stripe_s700</c>, <c>stripe_s700_devkit</c>, <c>stripe_s710</c>,
        /// <c>stripe_s710_devkit</c>, <c>stripe_t600</c>, <c>stripe_t600_devkit</c>,
        /// <c>verifone_P400</c>, <c>verifone_m425</c>, <c>verifone_p630</c>, <c>verifone_ux700</c>,
        /// <c>verifone_ux700_devkit</c>, <c>verifone_v660p</c>, or <c>verifone_v660p_devkit</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("device_type")]
        [STJS.JsonPropertyName("device_type")]
        public string DeviceType { get; set; }

        /// <summary>
        /// A location ID to filter the response list to only readers at the specific location.
        /// </summary>
        [JsonProperty("location")]
        [STJS.JsonPropertyName("location")]
        public string Location { get; set; }

        /// <summary>
        /// Filters readers by serial number.
        /// </summary>
        [JsonProperty("serial_number")]
        [STJS.JsonPropertyName("serial_number")]
        public string SerialNumber { get; set; }

        /// <summary>
        /// A status filter to filter readers to only offline or online readers.
        /// One of: <c>offline</c>, or <c>online</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
