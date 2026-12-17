// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Vault
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class NetworkTokenUnderlyingCard : StripeEntity<NetworkTokenUnderlyingCard>
    {
        /// <summary>
        /// The month the underlying card expires.
        /// </summary>
        [JsonProperty("exp_month")]
        [STJS.JsonPropertyName("exp_month")]
        public string ExpMonth { get; set; }

        /// <summary>
        /// The year the underlying card expires.
        /// </summary>
        [JsonProperty("exp_year")]
        [STJS.JsonPropertyName("exp_year")]
        public string ExpYear { get; set; }

        /// <summary>
        /// The last four digits of the underlying card number.
        /// </summary>
        [JsonProperty("last4")]
        [STJS.JsonPropertyName("last4")]
        public string Last4 { get; set; }

        /// <summary>
        /// The Payment Account Reference (PAR) for the underlying card.
        /// </summary>
        [JsonProperty("payment_account_reference")]
        [STJS.JsonPropertyName("payment_account_reference")]
        public string PaymentAccountReference { get; set; }
    }
}
