// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenOptions : INestedOptions
    {
        /// <summary>
        /// Network token cryptogram injections.
        /// </summary>
        [JsonProperty("cryptogram")]
        [STJS.JsonPropertyName("cryptogram")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenCryptogramOptions Cryptogram { get; set; }

        /// <summary>
        /// The electronic commerce indicator.
        /// </summary>
        [JsonProperty("electronic_commerce_indicator")]
        [STJS.JsonPropertyName("electronic_commerce_indicator")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenElectronicCommerceIndicatorOptions ElectronicCommerceIndicator { get; set; }

        /// <summary>
        /// The network token's zero-padded expiration month.
        /// </summary>
        [JsonProperty("expiry_month")]
        [STJS.JsonPropertyName("expiry_month")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenExpiryMonthOptions ExpiryMonth { get; set; }

        /// <summary>
        /// The network token's zero-padded expiration year.
        /// </summary>
        [JsonProperty("expiry_year")]
        [STJS.JsonPropertyName("expiry_year")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenExpiryYearOptions ExpiryYear { get; set; }

        /// <summary>
        /// The network token number.
        /// </summary>
        [JsonProperty("number")]
        [STJS.JsonPropertyName("number")]
        public OutboundRouteCreateRequestHandlingInjectionsCardStripeManagedNetworkTokenNumberOptions Number { get; set; }

        /// <summary>
        /// Whether to require a valid cryptogram. Defaults to <c>TRUE</c>.
        /// One of: <c>FALSE</c>, or <c>TRUE</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("require_cryptogram")]
        [STJS.JsonPropertyName("require_cryptogram")]
        public string RequireCryptogram { get; set; }
    }
}
