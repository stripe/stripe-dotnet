// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationAdditionalDetails : StripeEntity<PaymentEvaluationAdditionalDetails>
    {
        [JsonProperty("name_verification")]
        [STJS.JsonPropertyName("name_verification")]
        public PaymentEvaluationAdditionalDetailsNameVerification NameVerification { get; set; }
    }
}
