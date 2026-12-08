// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteResponseHandling : StripeEntity<OutboundRouteResponseHandling>
    {
        /// <summary>
        /// Response body redactions. Omit or pass an empty list to return the response unchanged.
        /// </summary>
        [JsonProperty("redactions")]
        [STJS.JsonPropertyName("redactions")]
        public List<OutboundRouteResponseHandlingRedaction> Redactions { get; set; }
    }
}
