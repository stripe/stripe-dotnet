// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteRequestHandlingInjectionsNetworkTokenCryptogram : StripeEntity<OutboundRouteRequestHandlingInjectionsNetworkTokenCryptogram>
    {
        /// <summary>
        /// The network token's dynamic CVC.
        /// </summary>
        [JsonProperty("dynamic_cvc")]
        [STJS.JsonPropertyName("dynamic_cvc")]
        public OutboundRouteRequestHandlingInjectionsNetworkTokenCryptogramDynamicCvc DynamicCvc { get; set; }

        /// <summary>
        /// The full-length network token cryptogram.
        /// </summary>
        [JsonProperty("token_cryptogram")]
        [STJS.JsonPropertyName("token_cryptogram")]
        public OutboundRouteRequestHandlingInjectionsNetworkTokenCryptogramTokenCryptogram TokenCryptogram { get; set; }
    }
}
