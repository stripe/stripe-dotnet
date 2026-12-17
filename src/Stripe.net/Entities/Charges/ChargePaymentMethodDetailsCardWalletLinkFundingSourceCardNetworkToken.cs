// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ChargePaymentMethodDetailsCardWalletLinkFundingSourceCardNetworkToken : StripeEntity<ChargePaymentMethodDetailsCardWalletLinkFundingSourceCardNetworkToken>
    {
        /// <summary>
        /// Two-digit number representing the network token's expiration month.
        /// </summary>
        [JsonProperty("exp_month")]
        [STJS.JsonPropertyName("exp_month")]
        public long ExpMonth { get; set; }

        /// <summary>
        /// Four-digit number representing the network token's expiration year.
        /// </summary>
        [JsonProperty("exp_year")]
        [STJS.JsonPropertyName("exp_year")]
        public long ExpYear { get; set; }

        /// <summary>
        /// Uniquely identifies this particular network token number.
        /// </summary>
        [JsonProperty("fingerprint")]
        [STJS.JsonPropertyName("fingerprint")]
        public string Fingerprint { get; set; }

        /// <summary>
        /// The last four digits of the network token.
        /// </summary>
        [JsonProperty("last4")]
        [STJS.JsonPropertyName("last4")]
        public string Last4 { get; set; }

        /// <summary>
        /// Indicates if Stripe used a network token, either user provided or Stripe managed when
        /// processing the transaction.
        /// </summary>
        [JsonProperty("used")]
        [STJS.JsonPropertyName("used")]
        public bool Used { get; set; }
    }
}
