// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateRequestHandlingInjectionsThreeDSecureOptions : INestedOptions
    {
        /// <summary>
        /// The authentication response.
        /// </summary>
        [JsonProperty("authentication_response")]
        [STJS.JsonPropertyName("authentication_response")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureAuthenticationResponseOptions AuthenticationResponse { get; set; }

        /// <summary>
        /// The cryptogram.
        /// </summary>
        [JsonProperty("cryptogram")]
        [STJS.JsonPropertyName("cryptogram")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureCryptogramOptions Cryptogram { get; set; }

        /// <summary>
        /// The cryptogram algorithm.
        /// </summary>
        [JsonProperty("cryptogram_algorithm")]
        [STJS.JsonPropertyName("cryptogram_algorithm")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureCryptogramAlgorithmOptions CryptogramAlgorithm { get; set; }

        /// <summary>
        /// The directory response.
        /// </summary>
        [JsonProperty("directory_response")]
        [STJS.JsonPropertyName("directory_response")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureDirectoryResponseOptions DirectoryResponse { get; set; }

        /// <summary>
        /// The directory server's transaction identifier.
        /// </summary>
        [JsonProperty("ds_transaction_id")]
        [STJS.JsonPropertyName("ds_transaction_id")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureDsTransactionIdOptions DsTransactionId { get; set; }

        /// <summary>
        /// The electronic commerce indicator.
        /// </summary>
        [JsonProperty("electronic_commerce_indicator")]
        [STJS.JsonPropertyName("electronic_commerce_indicator")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureElectronicCommerceIndicatorOptions ElectronicCommerceIndicator { get; set; }

        /// <summary>
        /// The protocol version.
        /// </summary>
        [JsonProperty("protocol_version")]
        [STJS.JsonPropertyName("protocol_version")]
        public OutboundRouteCreateRequestHandlingInjectionsThreeDSecureProtocolVersionOptions ProtocolVersion { get; set; }
    }
}
