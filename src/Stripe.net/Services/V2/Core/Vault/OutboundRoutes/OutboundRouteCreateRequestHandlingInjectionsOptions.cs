// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingInjectionsOptions : INestedOptions
    {
        /// <summary>
        /// Card injections.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public OutboundRouteCreateRequestHandlingInjectionsCardOptions Card { get; set; }

        /// <summary>
        /// CVC token injections.
        /// </summary>
        [JsonProperty("cvc")]
        [STJS.JsonPropertyName("cvc")]
        public OutboundRouteCreateRequestHandlingInjectionsCvcOptions Cvc { get; set; }

        /// <summary>
        /// Network token injections.
        /// </summary>
        [JsonProperty("network_token")]
        [STJS.JsonPropertyName("network_token")]
        public OutboundRouteCreateRequestHandlingInjectionsNetworkTokenOptions NetworkToken { get; set; }

        /// <summary>
        /// Token injections for 3D Secure.
        /// </summary>
        [JsonProperty("three_d_secure")]
        [STJS.JsonPropertyName("three_d_secure")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureOptions ThreeDSecure { get; set; }

        /// <summary>
        /// US bank account injections.
        /// </summary>
        [JsonProperty("us_bank_account")]
        [STJS.JsonPropertyName("us_bank_account")]
        public OutboundRouteCreateRequestHandlingInjectionsUsBankAccountOptions UsBankAccount { get; set; }
    }
}
