// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingInjectionsCardOptions : INestedOptions
    {
        /// <summary>
        /// The card's CVC.
        /// </summary>
        [JsonProperty("cvc")]
        [STJS.JsonPropertyName("cvc")]
        public OutboundRouteCreateRequestHandlingInjectionsCardCvcOptions Cvc { get; set; }

        /// <summary>
        /// The card's zero-padded expiration month.
        /// </summary>
        [JsonProperty("expiry_month")]
        [STJS.JsonPropertyName("expiry_month")]
        public OutboundRouteCreateRequestHandlingInjectionsCardExpiryMonthOptions ExpiryMonth { get; set; }

        /// <summary>
        /// The card's zero-padded expiration year.
        /// </summary>
        [JsonProperty("expiry_year")]
        [STJS.JsonPropertyName("expiry_year")]
        public OutboundRouteCreateRequestHandlingInjectionsCardExpiryYearOptions ExpiryYear { get; set; }

        /// <summary>
        /// The card number.
        /// </summary>
        [JsonProperty("number")]
        [STJS.JsonPropertyName("number")]
        public OutboundRouteCreateRequestHandlingInjectionsCardNumberOptions Number { get; set; }

        /// <summary>
        /// Stripe-managed network token injections. These take precedence over card injections at
        /// the same location. Stripe falls back to card details when it skips token injections.
        /// </summary>
        [JsonProperty("stripe_managed_network_token")]
        [STJS.JsonPropertyName("stripe_managed_network_token")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenOptions StripeManagedNetworkToken { get; set; }
    }
}
