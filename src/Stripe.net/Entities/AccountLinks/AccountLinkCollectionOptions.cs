// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountLinkCollectionOptions : StripeEntity<AccountLinkCollectionOptions>
    {
        /// <summary>
        /// Whether the platform asked Connect Onboarding to collect external account information
        /// from the connected account. Defaults to <c>true</c> when not specified.
        /// </summary>
        [JsonProperty("external_account_collection")]
        [STJS.JsonPropertyName("external_account_collection")]
        public bool ExternalAccountCollection { get; set; }
    }
}
