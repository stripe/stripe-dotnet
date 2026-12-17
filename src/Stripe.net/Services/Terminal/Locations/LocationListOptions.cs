// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class LocationListOptions : ListOptions
    {
        /// <summary>
        /// If present, filter locations by DeviceDeployGroup ID.
        /// </summary>
        [JsonProperty("device_deploy_group")]
        [STJS.JsonPropertyName("device_deploy_group")]
        public string DeviceDeployGroup { get; set; }
    }
}
