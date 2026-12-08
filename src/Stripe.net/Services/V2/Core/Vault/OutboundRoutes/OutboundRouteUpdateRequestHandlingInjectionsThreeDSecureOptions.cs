// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureOptions : INestedOptions
    {
        /// <summary>
        /// The authentication response.
        /// </summary>
        [JsonProperty("authentication_response")]
        [STJS.JsonPropertyName("authentication_response")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureAuthenticationResponseOptions AuthenticationResponse { get; set; }

        /// <summary>
        /// The cryptogram.
        /// </summary>
        [JsonProperty("cryptogram")]
        [STJS.JsonPropertyName("cryptogram")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureCryptogramOptions Cryptogram { get; set; }

        /// <summary>
        /// The cryptogram algorithm.
        /// </summary>
        [JsonProperty("cryptogram_algorithm")]
        [STJS.JsonPropertyName("cryptogram_algorithm")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureCryptogramAlgorithmOptions CryptogramAlgorithm { get; set; }

        /// <summary>
        /// The directory response.
        /// </summary>
        [JsonProperty("directory_response")]
        [STJS.JsonPropertyName("directory_response")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureDirectoryResponseOptions DirectoryResponse { get; set; }

        /// <summary>
        /// The directory server's transaction identifier.
        /// </summary>
        [JsonProperty("ds_transaction_id")]
        [STJS.JsonPropertyName("ds_transaction_id")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureDsTransactionIdOptions DsTransactionId { get; set; }

        /// <summary>
        /// The electronic commerce indicator.
        /// </summary>
        [JsonProperty("electronic_commerce_indicator")]
        [STJS.JsonPropertyName("electronic_commerce_indicator")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureElectronicCommerceIndicatorOptions ElectronicCommerceIndicator { get; set; }

        /// <summary>
        /// The protocol version.
        /// </summary>
        [JsonProperty("protocol_version")]
        [STJS.JsonPropertyName("protocol_version")]
        public OutboundRouteUpdateRequestHandlingInjectionsThreeDSecureProtocolVersionOptions ProtocolVersion { get; set; }
    }
}
