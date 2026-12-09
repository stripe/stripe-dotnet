// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteUpdateRequestHandlingInjectionsOptions : INestedOptions
    {
        /// <summary>
        /// Card injections.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public OutboundRouteUpdateRequestHandlingInjectionsCardOptions Card { get; set; }

        /// <summary>
        /// CVC token injections.
        /// </summary>
        [JsonProperty("cvc")]
        [STJS.JsonPropertyName("cvc")]
        public OutboundRouteUpdateRequestHandlingInjectionsCvcOptions Cvc { get; set; }

        /// <summary>
        /// Network token injections.
        /// </summary>
        [JsonProperty("network_token")]
        [STJS.JsonPropertyName("network_token")]
        public OutboundRouteUpdateRequestHandlingInjectionsNetworkTokenOptions NetworkToken { get; set; }

        /// <summary>
        /// Token injections for 3D Secure.
        /// </summary>
        [JsonProperty("three_d_secure")]
        [STJS.JsonPropertyName("three_d_secure")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureOptions ThreeDSecure { get; set; }

        /// <summary>
        /// US bank account injections.
        /// </summary>
        [JsonProperty("us_bank_account")]
        [STJS.JsonPropertyName("us_bank_account")]
        public OutboundRouteUpdateRequestHandlingInjectionsUsBankAccountOptions UsBankAccount { get; set; }
    }
}
