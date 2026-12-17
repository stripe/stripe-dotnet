// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ExtensionListOptions : V2.ListOptions
    {
        /// <summary>
        /// Only return Extensions implementing this interface.
        /// </summary>
        [JsonProperty("interface_id")]
        [STJS.JsonPropertyName("interface_id")]
        public string InterfaceId { get; set; }
    }
}
