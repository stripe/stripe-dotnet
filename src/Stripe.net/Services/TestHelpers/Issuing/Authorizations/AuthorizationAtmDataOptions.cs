// File generated from our OpenAPI spec
namespace Stripe.TestHelpers.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AuthorizationAtmDataOptions : INestedOptions
    {
        /// <summary>
        /// The ATM location to simulate, such as a street address or branch descriptor.
        /// </summary>
        [JsonProperty("location_descriptor")]
        [STJS.JsonPropertyName("location_descriptor")]
        public string LocationDescriptor { get; set; }

        /// <summary>
        /// The ATM institution or operator name, label, or identifier to simulate.
        /// </summary>
        [JsonProperty("name_descriptor")]
        [STJS.JsonPropertyName("name_descriptor")]
        public string NameDescriptor { get; set; }
    }
}
