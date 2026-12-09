// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRouteRequestHandlingInjectionsUsBankAccount : StripeEntity<OutboundRouteRequestHandlingInjectionsUsBankAccount>
    {
        /// <summary>
        /// The bank account number.
        /// </summary>
        [JsonProperty("account_number")]
        [STJS.JsonPropertyName("account_number")]
        public OutboundRouteRequestHandlingInjectionsUsBankAccountAccountNumber AccountNumber { get; set; }

        /// <summary>
        /// The bank routing number.
        /// </summary>
        [JsonProperty("routing_number")]
        [STJS.JsonPropertyName("routing_number")]
        public OutboundRouteRequestHandlingInjectionsUsBankAccountRoutingNumber RoutingNumber { get; set; }
    }
}
