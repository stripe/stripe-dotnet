// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ReaderConfirmConfigSurchargeOptions : INestedOptions
    {
        /// <summary>
        /// The surcharge amount to apply to the transaction in cents.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// The consent information for the surcharge.
        /// </summary>
        [JsonProperty("consent")]
        [STJS.JsonPropertyName("consent")]
        public ReaderConfirmConfigSurchargeConsentOptions Consent { get; set; }
    }
}
