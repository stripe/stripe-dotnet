// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionVersionSchemasConfiguration : StripeEntity<ExtensionVersionSchemasConfiguration>
    {
        /// <summary>
        /// JSON Schema defining the accepted shape of the value.
        /// </summary>
        [JsonProperty("json_schema")]
        [STJS.JsonPropertyName("json_schema")]
        public Dictionary<string, object> JsonSchema { get; set; }

        /// <summary>
        /// Format of the schema definition.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
