// File generated from our OpenAPI spec
namespace Stripe.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AuthorizationPendingRequest : StripeEntity<AuthorizationPendingRequest>
    {
        /// <summary>
        /// The additional amount Stripe will hold if the authorization is approved, in the card's
        /// <a
        /// href="https://docs.stripe.com/api#issuing_authorization_object-pending-request-currency">currency</a>
        /// and in the <a href="https://docs.stripe.com/currencies#zero-decimal">smallest currency
        /// unit</a>.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// Detailed breakdown of amount components. These amounts are denominated in
        /// <c>currency</c> and in the <a
        /// href="https://docs.stripe.com/currencies#zero-decimal">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("amount_details")]
        [STJS.JsonPropertyName("amount_details")]
        public AuthorizationPendingRequestAmountDetails AmountDetails { get; set; }

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The total amount to be held for this authorization request.
        /// </summary>
        [JsonProperty("hold_amount")]
        [STJS.JsonPropertyName("hold_amount")]
        public AuthorizationPendingRequestHoldAmount HoldAmount { get; set; }

        /// <summary>
        /// Breakdown of the amounts contributing to hold_amount.
        /// </summary>
        [JsonProperty("hold_amount_details")]
        [STJS.JsonPropertyName("hold_amount_details")]
        public AuthorizationPendingRequestHoldAmountDetails HoldAmountDetails { get; set; }

        /// <summary>
        /// If set <c>true</c>, you may provide <a
        /// href="https://docs.stripe.com/api/issuing/authorizations/approve#approve_issuing_authorization-amount">amount</a>
        /// to approve a lower amount than requested. You can't approve more than the requested
        /// amount, except for <a
        /// href="https://docs.stripe.com/issuing/purchases/authorizations#fuel-dispenser-authorizations">fuel
        /// dispenser status checks</a>.
        /// </summary>
        [JsonProperty("is_amount_controllable")]
        [STJS.JsonPropertyName("is_amount_controllable")]
        public bool IsAmountControllable { get; set; }

        /// <summary>
        /// The amount the merchant is requesting to be authorized in the <c>merchant_currency</c>.
        /// The amount is in the <a href="https://docs.stripe.com/currencies#zero-decimal">smallest
        /// currency unit</a>.
        /// </summary>
        [JsonProperty("merchant_amount")]
        [STJS.JsonPropertyName("merchant_amount")]
        public long MerchantAmount { get; set; }

        /// <summary>
        /// The local currency the merchant is requesting to authorize.
        /// </summary>
        [JsonProperty("merchant_currency")]
        [STJS.JsonPropertyName("merchant_currency")]
        public string MerchantCurrency { get; set; }

        /// <summary>
        /// The card network's estimate of the likelihood that an authorization is fraudulent. Takes
        /// on values between 1 and 99.
        /// </summary>
        [JsonProperty("network_risk_score")]
        [STJS.JsonPropertyName("network_risk_score")]
        public long? NetworkRiskScore { get; set; }
    }
}
