// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CustomerEvaluationSignalsAccountSharingAdditionalDetails : StripeEntity<CustomerEvaluationSignalsAccountSharingAdditionalDetails>
    {
        /// <summary>
        /// Whether the email address is disposable.
        /// </summary>
        [JsonProperty("is_disposable_email")]
        [STJS.JsonPropertyName("is_disposable_email")]
        public bool? IsDisposableEmail { get; set; }
    }
}
