// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OffSessionPaymentCreateRetriesOptions : INestedOptions
    {
        /// <summary>
        /// Whether Stripe retries this payment if an attempt fails. If <c>true</c>, Stripe follows
        /// the retry settings <a
        /// href="https://dashboard.stripe.com/settings/payment-retries">configured in your
        /// Dashboard</a>. If <c>false</c>, Stripe makes a single attempt and the payment fails if
        /// that attempt is unsuccessful.
        /// </summary>
        [JsonProperty("enabled")]
        [STJS.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The pre-configured retry policy to use for the payment.
        /// </summary>
        [JsonProperty("retry_policy")]
        [STJS.JsonPropertyName("retry_policy")]
        public string RetryPolicy { get; set; }
    }
}
