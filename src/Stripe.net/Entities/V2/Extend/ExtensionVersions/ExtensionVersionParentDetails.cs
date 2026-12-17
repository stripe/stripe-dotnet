// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionVersionParentDetails : StripeEntity<ExtensionVersionParentDetails>, IHasId
    {
        /// <summary>
        /// Details of the App and its installation, or null when the Extension is not provided by
        /// an App.
        /// </summary>
        [JsonProperty("app_details")]
        [STJS.JsonPropertyName("app_details")]
        public ExtensionVersionParentDetailsAppDetails AppDetails { get; set; }

        /// <summary>
        /// Current description of the parent Extension.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Unique identifier of the parent Extension.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Interface implemented by the parent Extension.
        /// </summary>
        [JsonProperty("interface_id")]
        [STJS.JsonPropertyName("interface_id")]
        public string InterfaceId { get; set; }

        /// <summary>
        /// Current display name of the parent Extension.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
