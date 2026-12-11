// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class DeviceAssetVersionUpdateOptions : BaseOptions
    {
        /// <summary>
        /// Field that contains app review related data.
        /// </summary>
        [JsonProperty("app_review")]
        [STJS.JsonPropertyName("app_review")]
        public DeviceAssetVersionAppReviewOptions AppReview { get; set; }
    }
}
