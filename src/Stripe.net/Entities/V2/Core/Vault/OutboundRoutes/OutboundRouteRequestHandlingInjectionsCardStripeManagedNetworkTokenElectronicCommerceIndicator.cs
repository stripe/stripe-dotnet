// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteRequestHandlingInjectionsCardStripeManagedNetworkTokenElectronicCommerceIndicator : StripeEntity<OutboundRouteRequestHandlingInjectionsCardStripeManagedNetworkTokenElectronicCommerceIndicator>
    {
        /// <summary>
        /// Where to inject the value in the request body.
        /// </summary>
        [JsonProperty("location")]
        [STJS.JsonPropertyName("location")]
        public string Location { get; set; }
    }
}
