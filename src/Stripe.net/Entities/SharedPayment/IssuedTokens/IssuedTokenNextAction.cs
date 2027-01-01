// File generated from our OpenAPI spec
namespace Stripe.SharedPayment
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class IssuedTokenNextAction : StripeEntity<IssuedTokenNextAction>
    {
        /// <summary>
        /// The selected verification method when <c>next_action.type</c> is <c>confirm_otp</c>.
        /// </summary>
        [JsonProperty("confirm_otp")]
        [STJS.JsonPropertyName("confirm_otp")]
        public IssuedTokenNextActionConfirmOtp ConfirmOtp { get; set; }

        /// <summary>
        /// Available verification methods when <c>next_action.type</c> is <c>initiate_otp</c>.
        /// </summary>
        [JsonProperty("initiate_otp")]
        [STJS.JsonPropertyName("initiate_otp")]
        public IssuedTokenNextActionInitiateOtp InitiateOtp { get; set; }

        /// <summary>
        /// Contains details for handling the next action by redirecting the customer. Present when
        /// <c>next_action.type</c> is <c>redirect_to_url</c>.
        /// </summary>
        [JsonProperty("redirect_to_url")]
        [STJS.JsonPropertyName("redirect_to_url")]
        public IssuedTokenNextActionRedirectToUrl RedirectToUrl { get; set; }

        /// <summary>
        /// Specifies the type of next action required. Determines which child attribute contains
        /// action details.
        /// One of: <c>confirm_otp</c>, <c>initiate_otp</c>, <c>redirect_to_url</c>, or
        /// <c>use_stripe_sdk</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Contains details for handling the next action using Stripe.js, iOS, or Android SDKs.
        /// Present when <c>next_action.type</c> is <c>use_stripe_sdk</c>.
        /// </summary>
        [JsonProperty("use_stripe_sdk")]
        [STJS.JsonPropertyName("use_stripe_sdk")]
        public IssuedTokenNextActionUseStripeSdk UseStripeSdk { get; set; }
    }
}
