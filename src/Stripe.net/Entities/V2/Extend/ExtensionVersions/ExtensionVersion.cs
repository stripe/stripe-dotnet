// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A published version of an Extension and the schemas needed to invoke it.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionVersion : StripeEntity<ExtensionVersion>, IHasId, IHasObject
    {
        /// <summary>
        /// Composite identifier formed from the Extension ID, @, and the complete semantic version.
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
        /// Time at which the object was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Reason this version cannot accept a new invocation, or null when it is available.
        /// One of: <c>version_archived</c>, or <c>version_deprecated</c>.
        /// </summary>
        [JsonProperty("eligibility_reason")]
        [STJS.JsonPropertyName("eligibility_reason")]
        public string EligibilityReason { get; set; }

        /// <summary>
        /// Unique identifier of the parent Extension.
        /// </summary>
        [JsonProperty("extension")]
        [STJS.JsonPropertyName("extension")]
        public string Extension { get; set; }

        /// <summary>
        /// Whether an existing usage in this account references this version.
        /// </summary>
        [JsonProperty("in_use")]
        [STJS.JsonPropertyName("in_use")]
        public bool InUse { get; set; }

        /// <summary>
        /// Whether the object belongs to live mode or test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Current details of the parent Extension.
        /// </summary>
        [JsonProperty("parent_details")]
        [STJS.JsonPropertyName("parent_details")]
        public ExtensionVersionParentDetails ParentDetails { get; set; }

        /// <summary>
        /// Schemas for configuration and method input and output.
        /// </summary>
        [JsonProperty("schemas")]
        [STJS.JsonPropertyName("schemas")]
        public ExtensionVersionSchemas Schemas { get; set; }

        /// <summary>
        /// Lifecycle status of this version.
        /// One of: <c>archived</c>, <c>available</c>, or <c>deprecated</c>.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Complete semantic version, including any prerelease and build metadata.
        /// </summary>
        [JsonProperty("version")]
        [STJS.JsonPropertyName("version")]
        public string Version { get; set; }
    }
}
