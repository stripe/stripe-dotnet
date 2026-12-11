// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationRulesDependencies : StripeEntity<PaymentEvaluationRulesDependencies>
    {
        /// <summary>
        /// Card data to report on the Payment Record.
        /// One of: <c>checks</c>, or <c>three_d_secure</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public List<string> Card { get; set; }
    }
}
