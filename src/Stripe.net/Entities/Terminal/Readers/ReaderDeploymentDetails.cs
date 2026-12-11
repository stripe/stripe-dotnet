// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderDeploymentDetails : StripeEntity<ReaderDeploymentDetails>
    {
        /// <summary>
        /// The result of the update.
        /// One of: <c>deferred_battery_insufficient</c>, <c>deferred_user</c>,
        /// <c>failed_download</c>, <c>failed_install</c>, <c>failed_unknown</c>, <c>pending</c>,
        /// <c>served</c>, or <c>success</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("completion_status")]
        [STJS.JsonPropertyName("completion_status")]
        public string CompletionStatus { get; set; }

        /// <summary>
        /// The DeployPlan this reader most recently checked for updates against.
        /// </summary>
        [JsonProperty("latest_deploy_plan")]
        [STJS.JsonPropertyName("latest_deploy_plan")]
        public string LatestDeployPlan { get; set; }
    }
}
