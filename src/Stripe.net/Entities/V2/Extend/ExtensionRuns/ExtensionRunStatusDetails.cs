// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionRunStatusDetails : StripeEntity<ExtensionRunStatusDetails>
    {
        /// <summary>
        /// Failure details, or null when the Run has not failed.
        /// </summary>
        [JsonProperty("failed")]
        [STJS.JsonPropertyName("failed")]
        public ExtensionRunStatusDetailsFailed Failed { get; set; }
    }
}
