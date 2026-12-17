// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanUninstallDeployStatusProgress : StripeEntity<DeployPlanUninstallDeployStatusProgress>
    {
        /// <summary>
        /// The number of devices on which the asset was successfully uninstalled.
        /// </summary>
        [JsonProperty("applied")]
        [STJS.JsonPropertyName("applied")]
        public long Applied { get; set; }

        /// <summary>
        /// The number of devices on which the asset failed to uninstall.
        /// </summary>
        [JsonProperty("error")]
        [STJS.JsonPropertyName("error")]
        public long Error { get; set; }

        /// <summary>
        /// The number of devices that have not yet checked the Terminal backend for the asset
        /// uninstallation request.
        /// </summary>
        [JsonProperty("pending")]
        [STJS.JsonPropertyName("pending")]
        public long Pending { get; set; }

        /// <summary>
        /// The number of devices to which the asset uninstallation request has been served.
        /// </summary>
        [JsonProperty("served")]
        [STJS.JsonPropertyName("served")]
        public long Served { get; set; }
    }
}
