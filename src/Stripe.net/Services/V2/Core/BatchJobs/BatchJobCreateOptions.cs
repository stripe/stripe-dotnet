// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class BatchJobCreateOptions : BaseOptions, IHasMetadata
    {
        /// <summary>
        /// The endpoint configuration for the batch job.
        /// </summary>
        [JsonProperty("endpoint")]
        [STJS.JsonPropertyName("endpoint")]
        public BatchJobCreateEndpointOptions Endpoint { get; set; }

        /// <summary>
        /// The metadata of the <c>batch_job</c>.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Notification suppression settings for the batch job.
        /// </summary>
        [JsonProperty("notification_suppression")]
        [STJS.JsonPropertyName("notification_suppression")]
        public BatchJobCreateNotificationSuppressionOptions NotificationSuppression { get; set; }

        /// <summary>
        /// Set to <c>false</c> to have Stripe validate your input file before executing any
        /// requests. Set to <c>true</c> to skip that file validation. Individual requests can still
        /// fail.
        /// </summary>
        [JsonProperty("skip_validation")]
        [STJS.JsonPropertyName("skip_validation")]
        public bool? SkipValidation { get; set; }
    }
}
