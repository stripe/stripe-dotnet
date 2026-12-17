// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionRunStatusDetailsFailed : StripeEntity<ExtensionRunStatusDetailsFailed>
    {
        /// <summary>
        /// Safe failure message without provider diagnostics or caller data.
        /// </summary>
        [JsonProperty("error_message")]
        [STJS.JsonPropertyName("error_message")]
        public string ErrorMessage { get; set; }
    }
}
