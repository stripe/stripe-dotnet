// File generated from our OpenAPI spec
namespace Stripe.ThreeDSecure
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AuthenticationFlowPreferenceFrictionless : StripeEntity<AuthenticationFlowPreferenceFrictionless>
    {
        /// <summary>
        /// Type of frictionless flow you requested for this 3DS Authentication.
        /// One of: <c>low_risk</c>, <c>low_value</c>, <c>none</c>, <c>sca_already_performed</c>,
        /// <c>secure_corporate_payment</c>, or <c>trust_list</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
