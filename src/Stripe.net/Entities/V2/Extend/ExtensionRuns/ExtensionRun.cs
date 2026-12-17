// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// The result of an Extension Version invocation.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionRun : StripeEntity<ExtensionRun>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier of the Run.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Account in which the invocation executed.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// Time at which execution completed.
        /// </summary>
        [JsonProperty("completed_at")]
        [STJS.JsonPropertyName("completed_at")]
        public DateTime CompletedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Time at which the object was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Composite identifier of the Extension Version invoked by this Run.
        /// </summary>
        [JsonProperty("extension_version")]
        [STJS.JsonPropertyName("extension_version")]
        public string ExtensionVersion { get; set; }

        /// <summary>
        /// Input provided to the invocation.
        /// </summary>
        [JsonProperty("input")]
        [STJS.JsonPropertyName("input")]
        public Dictionary<string, object> Input { get; set; }

        /// <summary>
        /// Whether the object belongs to live mode or test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Output returned by a successful invocation, or null when the Run has no successful
        /// output.
        /// </summary>
        [JsonProperty("output")]
        [STJS.JsonPropertyName("output")]
        public Dictionary<string, object> Output { get; set; }

        /// <summary>
        /// Time at which execution started.
        /// </summary>
        [JsonProperty("started_at")]
        [STJS.JsonPropertyName("started_at")]
        public DateTime StartedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Execution status of the Run.
        /// One of: <c>failed</c>, or <c>succeeded</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Additional status details. The failed detail is null when the Run has succeeded.
        /// </summary>
        [JsonProperty("status_details")]
        [STJS.JsonPropertyName("status_details")]
        public ExtensionRunStatusDetails StatusDetails { get; set; }
    }
}
