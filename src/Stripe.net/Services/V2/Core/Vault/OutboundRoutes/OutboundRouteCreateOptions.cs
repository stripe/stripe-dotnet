// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundRouteCreateOptions : BaseOptions
    {
        /// <summary>
        /// The request and response body format.
        /// One of: <c>FORM_URLENCODED</c>, <c>JSON</c>, or <c>XML</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("content_type")]
        [STJS.JsonPropertyName("content_type")]
        public string ContentType { get; set; }

        /// <summary>
        /// The destination hostname, without a scheme, port, path, or query string.
        /// </summary>
        [JsonProperty("host")]
        [STJS.JsonPropertyName("host")]
        public string Host { get; set; }

        /// <summary>
        /// A name for the route.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The HTTP operation permitted by the route.
        /// </summary>
        [JsonProperty("operation")]
        [STJS.JsonPropertyName("operation")]
        public OutboundRouteCreateOperationOptions Operation { get; set; }

        /// <summary>
        /// Optional configuration to transform the route's requests.
        /// </summary>
        [JsonProperty("request_handling")]
        [STJS.JsonPropertyName("request_handling")]
        public OutboundRouteCreateRequestHandlingOptions RequestHandling { get; set; }

        /// <summary>
        /// Optional configuration to transform the destination's responses.
        /// </summary>
        [JsonProperty("response_handling")]
        [STJS.JsonPropertyName("response_handling")]
        public OutboundRouteCreateResponseHandlingOptions ResponseHandling { get; set; }
    }
}
