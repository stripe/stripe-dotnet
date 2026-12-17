// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundSetupIntentCreateFromTokenOptions : BaseOptions
    {
        /// <summary>
        /// Used to reference the token the user wants to create an OSI off of.
        /// </summary>
        [JsonProperty("token")]
        [STJS.JsonPropertyName("token")]
        public string Token { get; set; }

        /// <summary>
        /// Specify which type of outbound money movement this credential should be set up for
        /// (payment | transfer). If not provided, defaults to payment.
        /// One of: <c>payment</c>, or <c>transfer</c>.
        /// </summary>
        [JsonProperty("usage_intent")]
        [STJS.JsonPropertyName("usage_intent")]
        public string UsageIntent { get; set; }
    }
}
