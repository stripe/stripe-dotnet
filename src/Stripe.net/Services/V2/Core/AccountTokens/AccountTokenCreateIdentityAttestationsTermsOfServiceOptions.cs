// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountTokenCreateIdentityAttestationsTermsOfServiceOptions : INestedOptions
    {
        /// <summary>
        /// Details on the Account's acceptance of the <a
        /// href="https://stripe.com/connect/updating-service-agreements#tos-acceptance">Stripe
        /// Services Agreement</a>; IP, date, and User Agent are expanded by Stripe.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public AccountTokenCreateIdentityAttestationsTermsOfServiceAccountOptions Account { get; set; }

        /// <summary>
        /// Details on the Account's acceptance of Treasury-specific terms of service; IP, date, and
        /// User Agent are expanded by Stripe.
        /// </summary>
        [JsonProperty("money_manager")]
        [STJS.JsonPropertyName("money_manager")]
        public AccountTokenCreateIdentityAttestationsTermsOfServiceMoneyManagerOptions MoneyManager { get; set; }
    }
}
