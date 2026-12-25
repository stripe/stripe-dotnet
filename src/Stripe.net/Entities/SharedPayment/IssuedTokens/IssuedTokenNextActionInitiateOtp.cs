// File generated from our OpenAPI spec
namespace Stripe.SharedPayment
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class IssuedTokenNextActionInitiateOtp : StripeEntity<IssuedTokenNextActionInitiateOtp>
    {
        /// <summary>
        /// The available issuer-provided methods for receiving a verification code.
        /// </summary>
        [JsonProperty("auth_methods")]
        [STJS.JsonPropertyName("auth_methods")]
        public List<IssuedTokenNextActionInitiateOtpAuthMethod> AuthMethods { get; set; }
    }
}
