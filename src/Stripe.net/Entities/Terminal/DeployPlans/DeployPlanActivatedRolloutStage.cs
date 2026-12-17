// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanActivatedRolloutStage : StripeEntity<DeployPlanActivatedRolloutStage>
    {
        /// <summary>
        /// Time at which the rollout stage completed. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("completed_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("completed_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime CompletedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Total number of devices in deploy group checking for updates since this stage was
        /// activated.
        /// </summary>
        [JsonProperty("connected_device_count")]
        [STJS.JsonPropertyName("connected_device_count")]
        public long ConnectedDeviceCount { get; set; }

        /// <summary>
        /// Total number of devices served for this deploy plan.
        /// </summary>
        [JsonProperty("cumulative_served_device_count")]
        [STJS.JsonPropertyName("cumulative_served_device_count")]
        public long CumulativeServedDeviceCount { get; set; }

        /// <summary>
        /// Percent value of stage from rollout plan.
        /// </summary>
        [JsonProperty("rollout_percent")]
        [STJS.JsonPropertyName("rollout_percent")]
        public long RolloutPercent { get; set; }

        /// <summary>
        /// Total number of devices in deploy group served updates from this deploy plan since the
        /// stage was activated.
        /// </summary>
        [JsonProperty("served_device_count")]
        [STJS.JsonPropertyName("served_device_count")]
        public long ServedDeviceCount { get; set; }

        /// <summary>
        /// Time at which the rollout stage started. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("started_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("started_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime StartedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
