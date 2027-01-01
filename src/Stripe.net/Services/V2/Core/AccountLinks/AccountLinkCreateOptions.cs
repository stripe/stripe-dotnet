// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountLinkCreateOptions : BaseOptions
    {
        /// <summary>
        /// The ID of the Account to create link for.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// What the account owner can do with the link, such as complete onboarding or update
        /// account information. Set <c>type</c> to <c>account_onboarding</c> to collect the
        /// information Stripe needs for the configurations already on the account. By default,
        /// Stripe asks only for information that's due now. Use <c>collection_options</c> to also
        /// ask for information that's due later.
        /// </summary>
        [JsonProperty("use_case")]
        [STJS.JsonPropertyName("use_case")]
        public AccountLinkCreateUseCaseOptions UseCase { get; set; }
    }
}
