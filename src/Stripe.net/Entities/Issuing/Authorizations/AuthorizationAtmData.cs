// File generated from our OpenAPI spec
namespace Stripe.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AuthorizationAtmData : StripeEntity<AuthorizationAtmData>
    {
        /// <summary>
        /// The ATM location as provided by the card network, such as a street address or branch
        /// descriptor. Not a validated postal address.
        /// </summary>
        [JsonProperty("location_descriptor")]
        [STJS.JsonPropertyName("location_descriptor")]
        public string LocationDescriptor { get; set; }

        /// <summary>
        /// The ATM institution or operator name, label, or identifier as provided by the card
        /// network. Not guaranteed to be human-readable.
        /// </summary>
        [JsonProperty("name_descriptor")]
        [STJS.JsonPropertyName("name_descriptor")]
        public string NameDescriptor { get; set; }
    }
}
