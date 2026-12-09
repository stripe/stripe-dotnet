// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteUpdateRequestHandlingInjectionsUsBankAccountOptions : INestedOptions
    {
        /// <summary>
        /// The bank account number.
        /// </summary>
        [JsonProperty("account_number")]
        [STJS.JsonPropertyName("account_number")]
        public OutboundRouteUpdateRequestHandlingInjectionsUsBankAccountAccountNumberOptions AccountNumber { get; set; }

        /// <summary>
        /// The bank routing number.
        /// </summary>
        [JsonProperty("routing_number")]
        [STJS.JsonPropertyName("routing_number")]
        public OutboundRouteUpdateRequestHandlingInjectionsUsBankAccountRoutingNumberOptions RoutingNumber { get; set; }
    }
}
