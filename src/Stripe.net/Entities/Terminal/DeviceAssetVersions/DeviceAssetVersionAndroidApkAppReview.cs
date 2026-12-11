// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeviceAssetVersionAndroidApkAppReview : StripeEntity<DeviceAssetVersionAndroidApkAppReview>
    {
        /// <summary>
        /// Optional instructions and test credentials for the app reviewer to complete review.
        /// </summary>
        [JsonProperty("instructions")]
        [STJS.JsonPropertyName("instructions")]
        public string Instructions { get; set; }

        /// <summary>
        /// Current P2PE compliance status.
        /// One of: <c>compliant</c>, <c>non_compliant</c>, or <c>unverified</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("p2pe_compliance_status")]
        [STJS.JsonPropertyName("p2pe_compliance_status")]
        public string P2peComplianceStatus { get; set; }
    }
}
