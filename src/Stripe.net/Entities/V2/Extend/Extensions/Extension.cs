// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// An Extension exposes installed functionality and its available versions to an account.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Extension : StripeEntity<Extension>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier of the Extension.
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
        /// Details of the App and its installation, or null when the Extension is not provided by
        /// an App.
        /// </summary>
        [JsonProperty("app_details")]
        [STJS.JsonPropertyName("app_details")]
        public ExtensionAppDetails AppDetails { get; set; }

        /// <summary>
        /// Time at which the object was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Current description of the Extension.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Whether an existing usage in this account references the Extension.
        /// </summary>
        [JsonProperty("in_use")]
        [STJS.JsonPropertyName("in_use")]
        public bool InUse { get; set; }

        /// <summary>
        /// Interface implemented by the Extension.
        /// </summary>
        [JsonProperty("interface_id")]
        [STJS.JsonPropertyName("interface_id")]
        public string InterfaceId { get; set; }

        /// <summary>
        /// Composite identifier of the newest available version, or null when none is available.
        /// </summary>
        [JsonProperty("latest_available_version")]
        [STJS.JsonPropertyName("latest_available_version")]
        public string LatestAvailableVersion { get; set; }

        /// <summary>
        /// Whether the object belongs to live mode or test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Current display name of the Extension.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
