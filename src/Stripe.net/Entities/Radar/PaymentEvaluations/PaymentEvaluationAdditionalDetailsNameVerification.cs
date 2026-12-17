// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationAdditionalDetailsNameVerification : StripeEntity<PaymentEvaluationAdditionalDetailsNameVerification>
    {
        /// <summary>
        /// The name verification result.
        /// One of: <c>fail</c>, <c>not_provided</c>, <c>partial_match</c>, <c>pass</c>, or
        /// <c>unavailable</c>.
        /// </summary>
        [JsonProperty("outcome")]
        [STJS.JsonPropertyName("outcome")]
        public string Outcome { get; set; }
    }
}
