// File generated from our OpenAPI spec
namespace Stripe.V2
{
    using System.Net;
    using System.Text.Json;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class CannotProceedException : StripeException
    {
        private CannotProceedException(
            HttpStatusCode httpStatusCode,
            StripeError stripeError,
            string message,
            string reason,
            string testClock)
            : base(httpStatusCode, stripeError)
        {
            this.Reason = reason;
            this.TestClock = testClock;
        }

        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// The test clock that is advancing.
        /// </summary>
        [JsonProperty("test_clock")]
        [STJS.JsonPropertyName("test_clock")]
        public string TestClock { get; set; }

        internal static CannotProceedException Parse(
            HttpStatusCode httpStatusCode,
            JsonElement body)
        {
            var stripeError = CannotProceedError.FromJson<CannotProceedError>(body);
            return new CannotProceedException(httpStatusCode, stripeError, stripeError.Message, stripeError.Reason, stripeError.TestClock);
        }
    }
}