// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class SetupIntentPaymentMethodOptionsVippsMandateOptions : StripeEntity<SetupIntentPaymentMethodOptionsVippsMandateOptions>
    {
        /// <summary>
        /// Three-letter ISO currency code for the agreement, in lowercase.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// HTTPS URL where the customer can manage the agreement. Required for Norwegian merchants.
        /// </summary>
        [JsonProperty("management_url")]
        [STJS.JsonPropertyName("management_url")]
        public string ManagementUrl { get; set; }

        /// <summary>
        /// Product name displayed when the customer approves the agreement.
        /// </summary>
        [JsonProperty("product_name")]
        [STJS.JsonPropertyName("product_name")]
        public string ProductName { get; set; }
    }
}
