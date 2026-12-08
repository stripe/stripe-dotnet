// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CustomerEvaluationSignalsMultiAccountingAdditionalDetails : StripeEntity<CustomerEvaluationSignalsMultiAccountingAdditionalDetails>
    {
        /// <summary>
        /// Whether the device fingerprint is reused.
        /// </summary>
        [JsonProperty("is_device_fingerprint_reuse")]
        [STJS.JsonPropertyName("is_device_fingerprint_reuse")]
        public bool? IsDeviceFingerprintReuse { get; set; }

        /// <summary>
        /// Whether the email address is disposable.
        /// </summary>
        [JsonProperty("is_disposable_email")]
        [STJS.JsonPropertyName("is_disposable_email")]
        public bool? IsDisposableEmail { get; set; }

        /// <summary>
        /// Whether the email address is reused.
        /// </summary>
        [JsonProperty("is_email_reuse")]
        [STJS.JsonPropertyName("is_email_reuse")]
        public bool? IsEmailReuse { get; set; }

        /// <summary>
        /// Whether the IP address is reused.
        /// </summary>
        [JsonProperty("is_ip_reuse")]
        [STJS.JsonPropertyName("is_ip_reuse")]
        public bool? IsIpReuse { get; set; }
    }
}
