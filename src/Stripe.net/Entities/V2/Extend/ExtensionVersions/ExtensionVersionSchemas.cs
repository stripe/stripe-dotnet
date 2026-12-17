// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionVersionSchemas : StripeEntity<ExtensionVersionSchemas>
    {
        /// <summary>
        /// Configuration schema for product consumers such as Billing, not API invocation.
        /// </summary>
        [JsonProperty("configuration")]
        [STJS.JsonPropertyName("configuration")]
        public ExtensionVersionSchemasConfiguration Configuration { get; set; }

        /// <summary>
        /// Schema for all caller-provided invocation arguments.
        /// </summary>
        [JsonProperty("input")]
        [STJS.JsonPropertyName("input")]
        public ExtensionVersionSchemasInput Input { get; set; }

        /// <summary>
        /// Schema for the invocation result.
        /// </summary>
        [JsonProperty("output")]
        [STJS.JsonPropertyName("output")]
        public ExtensionVersionSchemasOutput Output { get; set; }
    }
}
