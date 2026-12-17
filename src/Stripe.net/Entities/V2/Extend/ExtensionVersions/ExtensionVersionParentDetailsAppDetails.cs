// File generated from our OpenAPI spec
namespace Stripe.V2.Extend
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ExtensionVersionParentDetailsAppDetails : StripeEntity<ExtensionVersionParentDetailsAppDetails>, IHasId
    {
        /// <summary>
        /// Unique identifier of the App installation in the target account.
        /// </summary>
        [JsonProperty("app_install")]
        [STJS.JsonPropertyName("app_install")]
        public string AppInstall { get; set; }

        /// <summary>
        /// Public identifier of the App.
        /// </summary>
        [JsonProperty("app_public_id")]
        [STJS.JsonPropertyName("app_public_id")]
        public string AppPublicId { get; set; }

        /// <summary>
        /// Unique identifier of the App.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }
    }
}
