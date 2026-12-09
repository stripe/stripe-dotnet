// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenCryptogramOptions : INestedOptions
    {
        /// <summary>
        /// The network token's dynamic CVC.
        /// </summary>
        [JsonProperty("dynamic_cvc")]
        [STJS.JsonPropertyName("dynamic_cvc")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenCryptogramDynamicCvcOptions DynamicCvc { get; set; }

        /// <summary>
        /// The full-length network token cryptogram.
        /// </summary>
        [JsonProperty("token_cryptogram")]
        [STJS.JsonPropertyName("token_cryptogram")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenCryptogramTokenCryptogramOptions TokenCryptogram { get; set; }
    }
}
