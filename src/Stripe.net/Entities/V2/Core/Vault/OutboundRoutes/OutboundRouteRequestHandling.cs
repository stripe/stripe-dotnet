// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteRequestHandling : StripeEntity<OutboundRouteRequestHandling>
    {
        /// <summary>
        /// Injections for the request body.
        /// </summary>
        [JsonProperty("injections")]
        [STJS.JsonPropertyName("injections")]
        public OutboundRouteRequestHandlingInjections Injections { get; set; }
    }
}
