// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentAttemptRecordFailureDetails : StripeEntity<PaymentAttemptRecordFailureDetails>
    {
        /// <summary>
        /// For some errors that could be handled programmatically, a short string indicating the <a
        /// href="https://docs.stripe.com/error-codes">error code</a> reported.
        /// </summary>
        [JsonProperty("code")]
        [STJS.JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// The normalized Stripe <a href="https://docs.stripe.com/declines/codes">decline code</a>
        /// for the failure, if available. Adds detail to <c>code</c>, which is the main reason for
        /// the failure. Mostly present for card declines.
        /// </summary>
        [JsonProperty("decline_code")]
        [STJS.JsonPropertyName("decline_code")]
        public string DeclineCode { get; set; }

        /// <summary>
        /// A human-readable message providing more details about the error. For card errors, these
        /// messages can be shown to your users.
        /// </summary>
        [JsonProperty("message")]
        [STJS.JsonPropertyName("message")]
        public string Message { get; set; }

        /// <summary>
        /// The raw decline code reported by the processor.
        /// </summary>
        [JsonProperty("processor_decline_code")]
        [STJS.JsonPropertyName("processor_decline_code")]
        public string ProcessorDeclineCode { get; set; }

        /// <summary>
        /// The raw message reported by the processor.
        /// </summary>
        [JsonProperty("processor_message")]
        [STJS.JsonPropertyName("processor_message")]
        public string ProcessorMessage { get; set; }

        /// <summary>
        /// The type of failure that occurred.
        /// One of: <c>authentication_failed</c>, <c>authorization_failed</c>,
        /// <c>authorization_partially_failed</c>, or <c>capture_failed</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
