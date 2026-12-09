// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteRequestHandlingInjectionsCvc : StripeEntity<OutboundRouteRequestHandlingInjectionsCvc>
    {
        /// <summary>
        /// The CVC.
        /// </summary>
        [JsonProperty("value")]
        [STJS.JsonPropertyName("value")]
        public OutboundRouteRequestHandlingInjectionsCvcValue Value { get; set; }
    }
}
