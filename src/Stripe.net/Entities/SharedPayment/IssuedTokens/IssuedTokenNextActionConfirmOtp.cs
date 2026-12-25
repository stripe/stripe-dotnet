// File generated from our OpenAPI spec
namespace Stripe.SharedPayment
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class IssuedTokenNextActionConfirmOtp : StripeEntity<IssuedTokenNextActionConfirmOtp>
    {
        /// <summary>
        /// The selected authentication method ID.
        /// </summary>
        [JsonProperty("auth_method_id")]
        [STJS.JsonPropertyName("auth_method_id")]
        public string AuthMethodId { get; set; }
    }
}
