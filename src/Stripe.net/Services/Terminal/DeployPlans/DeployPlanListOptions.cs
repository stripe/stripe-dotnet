// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeployPlanListOptions : ListOptions
    {
        /// <summary>
        /// The ID of DeviceDeployGroup that attaches with DeployPlans.
        /// </summary>
        [JsonProperty("device_deploy_group")]
        [STJS.JsonPropertyName("device_deploy_group")]
        public string DeviceDeployGroup { get; set; }

        /// <summary>
        /// One or more current statuses of DeployPlans.
        /// One of: <c>active</c>, <c>canceled</c>, <c>completed</c>, <c>paused</c>, or
        /// <c>submitted</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public List<string> Status { get; set; }
    }
}
