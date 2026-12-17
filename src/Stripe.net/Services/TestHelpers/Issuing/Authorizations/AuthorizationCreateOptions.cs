// File generated from our OpenAPI spec
namespace Stripe.TestHelpers.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AuthorizationCreateOptions : BaseOptions
    {
        /// <summary>
        /// The total amount to attempt to authorize. This amount is in the provided currency, or
        /// defaults to the card's currency, and in the <a
        /// href="https://docs.stripe.com/currencies#zero-decimal">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// Detailed breakdown of amount components. These amounts are denominated in
        /// <c>currency</c> and in the <a
        /// href="https://docs.stripe.com/currencies#zero-decimal">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("amount_details")]
        [STJS.JsonPropertyName("amount_details")]
        public AuthorizationAmountDetailsOptions AmountDetails { get; set; }

        /// <summary>
        /// Details about ATM activity to simulate. Only allowed when <c>merchant_data.category</c>
        /// is <c>automated_cash_disburse</c>.
        /// </summary>
        [JsonProperty("atm_data")]
        [STJS.JsonPropertyName("atm_data")]
        public AuthorizationAtmDataOptions AtmData { get; set; }

        /// <summary>
        /// How the card details were provided. Defaults to online.
        /// One of: <c>chip</c>, <c>contactless</c>, <c>keyed_in</c>, <c>online</c>, or
        /// <c>swipe</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("authorization_method")]
        [STJS.JsonPropertyName("authorization_method")]
        public string AuthorizationMethod { get; set; }

        /// <summary>
        /// Card associated with this authorization.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public string Card { get; set; }

        /// <summary>
        /// The currency of the authorization. If not provided, defaults to the currency of the
        /// card. Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO
        /// currency code</a>, in lowercase. Must be a <a
        /// href="https://stripe.com/docs/currencies">supported currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// Fleet-specific information for authorizations using Fleet cards.
        /// </summary>
        [JsonProperty("fleet")]
        [STJS.JsonPropertyName("fleet")]
        public AuthorizationFleetOptions Fleet { get; set; }

        /// <summary>
        /// Probability that this transaction can be disputed in the event of fraud. Assessed by
        /// comparing the characteristics of the authorization to card network rules.
        /// One of: <c>neutral</c>, <c>unknown</c>, <c>very_likely</c>, or <c>very_unlikely</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("fraud_disputability_likelihood")]
        [STJS.JsonPropertyName("fraud_disputability_likelihood")]
        public string FraudDisputabilityLikelihood { get; set; }

        /// <summary>
        /// Information about fuel that was purchased with this transaction.
        /// </summary>
        [JsonProperty("fuel")]
        [STJS.JsonPropertyName("fuel")]
        public AuthorizationFuelOptions Fuel { get; set; }

        /// <summary>
        /// Healthcare-specific information for IIAS-eligible authorizations.
        /// </summary>
        [JsonProperty("healthcare")]
        [STJS.JsonPropertyName("healthcare")]
        public AuthorizationHealthcareOptions Healthcare { get; set; }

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
        public bool? IsAmountControllable { get; set; }

        /// <summary>
        /// The total amount to attempt to authorize. This amount is in the provided merchant
        /// currency, and in the <a href="https://docs.stripe.com/currencies#zero-decimal">smallest
        /// currency unit</a>.
        /// </summary>
        [JsonProperty("merchant_amount")]
        [STJS.JsonPropertyName("merchant_amount")]
        public long? MerchantAmount { get; set; }

        /// <summary>
        /// Exchange rate from merchant amount to cardholder amount, expressed in minor units. Must
        /// be finite and positive for different currencies. Matching currencies ignore the supplied
        /// numeric rate and use 1.0.
        /// </summary>
        [JsonProperty("merchant_amount_exchange_rate")]
        [STJS.JsonPropertyName("merchant_amount_exchange_rate")]
        public decimal? MerchantAmountExchangeRate { get; set; }

        /// <summary>
        /// The currency of the authorization. If not provided, defaults to the currency of the
        /// card. Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO
        /// currency code</a>, in lowercase. Must be a <a
        /// href="https://stripe.com/docs/currencies">supported currency</a>.
        /// </summary>
        [JsonProperty("merchant_currency")]
        [STJS.JsonPropertyName("merchant_currency")]
        public string MerchantCurrency { get; set; }

        /// <summary>
        /// Details about the seller (grocery store, e-commerce website, etc.) where the card
        /// authorization happened. Provide <c>merchant_data.state</c> and
        /// <c>merchant_data.postal_code</c> only if <c>merchant_data.country</c> is <c>US</c> or
        /// <c>CA</c>, or they will be ignored.
        /// </summary>
        [JsonProperty("merchant_data")]
        [STJS.JsonPropertyName("merchant_data")]
        public AuthorizationMerchantDataOptions MerchantData { get; set; }

        /// <summary>
        /// Details about the authorization, such as identifiers, set by the card network.
        /// </summary>
        [JsonProperty("network_data")]
        [STJS.JsonPropertyName("network_data")]
        public AuthorizationNetworkDataOptions NetworkData { get; set; }

        /// <summary>
        /// The point-of-sale initiation condition for this test authorization.
        /// One of: <c>account_verification</c>, <c>card_not_present</c>, <c>card_present</c>,
        /// <c>e_commerce</c>, <c>key_entered_pos</c>, <c>other</c>, <c>pin_entered</c>, or
        /// <c>recurring_or_moto</c>.
        /// </summary>
        [JsonProperty("pos_condition")]
        [STJS.JsonPropertyName("pos_condition")]
        public string PosCondition { get; set; }

        /// <summary>
        /// Stripe’s assessment of the fraud risk for this authorization.
        /// </summary>
        [JsonProperty("risk_assessment")]
        [STJS.JsonPropertyName("risk_assessment")]
        public AuthorizationRiskAssessmentOptions RiskAssessment { get; set; }

        /// <summary>
        /// The type of the authorization object, for example a payment authorization, an original
        /// credit authorization, or a refund authorization.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Verifications that Stripe performed on information that the cardholder provided to the
        /// merchant.
        /// </summary>
        [JsonProperty("verification_data")]
        [STJS.JsonPropertyName("verification_data")]
        public AuthorizationVerificationDataOptions VerificationData { get; set; }

        /// <summary>
        /// The digital wallet used for this transaction. One of <c>apple_pay</c>,
        /// <c>google_pay</c>, or <c>samsung_pay</c>. Will populate as <c>null</c> when no digital
        /// wallet was utilized.
        /// One of: <c>apple_pay</c>, <c>google_pay</c>, or <c>samsung_pay</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("wallet")]
        [STJS.JsonPropertyName("wallet")]
        public string Wallet { get; set; }
    }
}
