// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// An OutboundRoute configures a destination for the <a
    /// href="https://stripe.com/payments/outbound-proxy">outbound proxy</a>, including where
    /// Stripe injects vaulted credentials and redacts response fields.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OutboundRoute : StripeEntity<OutboundRoute>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the route.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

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
        /// Created timestamp.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// The destination hostname, without a scheme, port, path, or query string.
        /// </summary>
        [JsonProperty("host")]
        [STJS.JsonPropertyName("host")]
        public string Host { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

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
        public OutboundRouteOperation Operation { get; set; }

        /// <summary>
        /// The Stripe-generated URL for making outbound requests through this route.
        /// </summary>
        [JsonProperty("proxy_url")]
        [STJS.JsonPropertyName("proxy_url")]
        public string ProxyUrl { get; set; }

        /// <summary>
        /// Optional configuration to transform the route's requests.
        /// </summary>
        [JsonProperty("request_handling")]
        [STJS.JsonPropertyName("request_handling")]
        public OutboundRouteRequestHandling RequestHandling { get; set; }

        /// <summary>
        /// Optional configuration to transform the destination's responses.
        /// </summary>
        [JsonProperty("response_handling")]
        [STJS.JsonPropertyName("response_handling")]
        public OutboundRouteResponseHandling ResponseHandling { get; set; }
    }
}
