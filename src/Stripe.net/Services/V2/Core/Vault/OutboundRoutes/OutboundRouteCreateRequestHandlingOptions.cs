// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingOptions : INestedOptions
    {
        /// <summary>
        /// Injections for the request body.
        /// </summary>
        [JsonProperty("injections")]
        [STJS.JsonPropertyName("injections")]
        public OutboundRouteCreateRequestHandlingInjectionsOptions Injections { get; set; }
    }
}
