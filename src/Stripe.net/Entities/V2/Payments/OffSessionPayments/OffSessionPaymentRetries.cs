// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OffSessionPaymentRetries : StripeEntity<OffSessionPaymentRetries>
    {
        /// <summary>
        /// Number of authorization attempts so far.
        /// </summary>
        [JsonProperty("attempts")]
        [STJS.JsonPropertyName("attempts")]
        public long Attempts { get; set; }

        /// <summary>
        /// Whether Stripe retries this payment if an attempt fails, following the retry settings in
        /// your Dashboard. If <c>false</c>, the payment fails after a single unsuccessful attempt.
        /// </summary>
        [JsonProperty("enabled")]
        [STJS.JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        /// <summary>
        /// The pre-configured retry policy to use for the payment.
        /// </summary>
        [JsonProperty("retry_policy")]
        [STJS.JsonPropertyName("retry_policy")]
        public string RetryPolicy { get; set; }
    }
}
