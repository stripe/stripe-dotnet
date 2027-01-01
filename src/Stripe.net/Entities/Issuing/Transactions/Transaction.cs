// File generated from our OpenAPI spec
namespace Stripe.Issuing
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Any use of an <a href="https://docs.stripe.com/issuing">issued card</a> that results in
    /// funds entering or leaving your Stripe account, such as a completed purchase or refund,
    /// is represented by an Issuing <c>Transaction</c> object.
    ///
    /// Related guide: <a href="https://docs.stripe.com/issuing/purchases/transactions">Issued
    /// card transactions</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Transaction : StripeEntity<Transaction>, IHasId, IHasMetadata, IHasObject, IBalanceTransactionSource
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The transaction amount, which will be reflected in your balance. This amount is in your
        /// currency and in the <a href="https://docs.stripe.com/currencies#zero-decimal">smallest
        /// currency unit</a>.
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
        public TransactionAmountDetails AmountDetails { get; set; }

        /// <summary>
        /// Details about ATM activity, such as the ATM name and location. Present only for ATM
        /// transactions (MCC 6011) on supported networks; null otherwise.
        /// </summary>
        [JsonProperty("atm_data")]
        [STJS.JsonPropertyName("atm_data")]
        public TransactionAtmData AtmData { get; set; }

        #region Expandable Authorization

        /// <summary>
        /// (ID of the Authorization)
        /// The <c>Authorization</c> object that led to this transaction.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string AuthorizationId
        {
            get => this.InternalAuthorization?.Id;
            set => this.InternalAuthorization = SetExpandableFieldId(value, this.InternalAuthorization);
        }

        /// <summary>
        /// (Expanded)
        /// The <c>Authorization</c> object that led to this transaction.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Authorization Authorization
        {
            get => this.InternalAuthorization?.ExpandedObject;
            set => this.InternalAuthorization = SetExpandableFieldObject(value, this.InternalAuthorization);
        }

        [JsonProperty("authorization")]
        [JsonConverter(typeof(ExpandableFieldConverter<Authorization>))]
        [STJS.JsonPropertyName("authorization")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Authorization>))]
        internal ExpandableField<Authorization> InternalAuthorization { get; set; }
        #endregion

        #region Expandable BalanceTransaction

        /// <summary>
        /// (ID of the BalanceTransaction)
        /// ID of the <a href="https://docs.stripe.com/api/balance_transactions">balance
        /// transaction</a> associated with this transaction.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string BalanceTransactionId
        {
            get => this.InternalBalanceTransaction?.Id;
            set => this.InternalBalanceTransaction = SetExpandableFieldId(value, this.InternalBalanceTransaction);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the <a href="https://docs.stripe.com/api/balance_transactions">balance
        /// transaction</a> associated with this transaction.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public BalanceTransaction BalanceTransaction
        {
            get => this.InternalBalanceTransaction?.ExpandedObject;
            set => this.InternalBalanceTransaction = SetExpandableFieldObject(value, this.InternalBalanceTransaction);
        }

        [JsonProperty("balance_transaction")]
        [JsonConverter(typeof(ExpandableFieldConverter<BalanceTransaction>))]
        [STJS.JsonPropertyName("balance_transaction")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<BalanceTransaction>))]
        internal ExpandableField<BalanceTransaction> InternalBalanceTransaction { get; set; }
        #endregion

        #region Expandable Card

        /// <summary>
        /// (ID of the Card)
        /// The card used to make this transaction.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CardId
        {
            get => this.InternalCard?.Id;
            set => this.InternalCard = SetExpandableFieldId(value, this.InternalCard);
        }

        /// <summary>
        /// (Expanded)
        /// The card used to make this transaction.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Card Card
        {
            get => this.InternalCard?.ExpandedObject;
            set => this.InternalCard = SetExpandableFieldObject(value, this.InternalCard);
        }

        [JsonProperty("card")]
        [JsonConverter(typeof(ExpandableFieldConverter<Card>))]
        [STJS.JsonPropertyName("card")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Card>))]
        internal ExpandableField<Card> InternalCard { get; set; }
        #endregion

        #region Expandable Cardholder

        /// <summary>
        /// (ID of the Cardholder)
        /// The cardholder to whom this transaction belongs.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CardholderId
        {
            get => this.InternalCardholder?.Id;
            set => this.InternalCardholder = SetExpandableFieldId(value, this.InternalCardholder);
        }

        /// <summary>
        /// (Expanded)
        /// The cardholder to whom this transaction belongs.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Cardholder Cardholder
        {
            get => this.InternalCardholder?.ExpandedObject;
            set => this.InternalCardholder = SetExpandableFieldObject(value, this.InternalCardholder);
        }

        [JsonProperty("cardholder")]
        [JsonConverter(typeof(ExpandableFieldConverter<Cardholder>))]
        [STJS.JsonPropertyName("cardholder")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Cardholder>))]
        internal ExpandableField<Cardholder> InternalCardholder { get; set; }
        #endregion

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Array of onchain crypto transactions linked to this resource.
        /// </summary>
        [JsonProperty("crypto_transactions")]
        [STJS.JsonPropertyName("crypto_transactions")]
        public List<TransactionCryptoTransaction> CryptoTransactions { get; set; }

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        #region Expandable Dispute

        /// <summary>
        /// (ID of the Dispute)
        /// If you've disputed the transaction, the ID of the dispute.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string DisputeId
        {
            get => this.InternalDispute?.Id;
            set => this.InternalDispute = SetExpandableFieldId(value, this.InternalDispute);
        }

        /// <summary>
        /// (Expanded)
        /// If you've disputed the transaction, the ID of the dispute.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Dispute Dispute
        {
            get => this.InternalDispute?.ExpandedObject;
            set => this.InternalDispute = SetExpandableFieldObject(value, this.InternalDispute);
        }

        [JsonProperty("dispute")]
        [JsonConverter(typeof(ExpandableFieldConverter<Dispute>))]
        [STJS.JsonPropertyName("dispute")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Dispute>))]
        internal ExpandableField<Dispute> InternalDispute { get; set; }
        #endregion

        /// <summary>
        /// Details about the credential used on this transaction, if flexed.
        /// </summary>
        [JsonProperty("flexible_credential")]
        [STJS.JsonPropertyName("flexible_credential")]
        public TransactionFlexibleCredential FlexibleCredential { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The amount that the merchant will receive, denominated in <c>merchant_currency</c> and
        /// in the <a href="https://docs.stripe.com/currencies#zero-decimal">smallest currency
        /// unit</a>. It will be different from <c>amount</c> if the merchant is taking payment in a
        /// different currency.
        /// </summary>
        [JsonProperty("merchant_amount")]
        [STJS.JsonPropertyName("merchant_amount")]
        public long MerchantAmount { get; set; }

        /// <summary>
        /// The exchange rate used by the network to convert the <c>merchant_amount</c> to
        /// <c>amount</c>. The <c>merchant_amount</c> multiplied with this rate will equal to the
        /// <c>amount</c>.
        /// </summary>
        [JsonProperty("merchant_amount_exchange_rate")]
        [STJS.JsonPropertyName("merchant_amount_exchange_rate")]
        public decimal? MerchantAmountExchangeRate { get; set; }

        /// <summary>
        /// The currency with which the merchant is taking payment.
        /// </summary>
        [JsonProperty("merchant_currency")]
        [STJS.JsonPropertyName("merchant_currency")]
        public string MerchantCurrency { get; set; }

        [JsonProperty("merchant_data")]
        [STJS.JsonPropertyName("merchant_data")]
        public AuthorizationMerchantData MerchantData { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Details about the transaction, such as processing dates, set by the card network.
        /// </summary>
        [JsonProperty("network_data")]
        [STJS.JsonPropertyName("network_data")]
        public TransactionNetworkData NetworkData { get; set; }

        /// <summary>
        /// Additional purchase information that is optionally provided by the merchant.
        /// </summary>
        [JsonProperty("purchase_details")]
        [STJS.JsonPropertyName("purchase_details")]
        public TransactionPurchaseDetails PurchaseDetails { get; set; }

        /// <summary>
        /// Redaction status of this transaction. If the transaction is not redacted, this field
        /// will be null.
        /// </summary>
        [JsonProperty("redaction")]
        [STJS.JsonPropertyName("redaction")]
        public TransactionRedaction Redaction { get; set; }

        #region Expandable Settlement

        /// <summary>
        /// (ID of the Settlement)
        /// The ID of the <a href="https://docs.stripe.com/api/issuing/settlements">settlement</a>
        /// to which this transaction belongs.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string SettlementId
        {
            get => this.InternalSettlement?.Id;
            set => this.InternalSettlement = SetExpandableFieldId(value, this.InternalSettlement);
        }

        /// <summary>
        /// (Expanded)
        /// The ID of the <a href="https://docs.stripe.com/api/issuing/settlements">settlement</a>
        /// to which this transaction belongs.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Settlement Settlement
        {
            get => this.InternalSettlement?.ExpandedObject;
            set => this.InternalSettlement = SetExpandableFieldObject(value, this.InternalSettlement);
        }

        [JsonProperty("settlement")]
        [JsonConverter(typeof(ExpandableFieldConverter<Settlement>))]
        [STJS.JsonPropertyName("settlement")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Settlement>))]
        internal ExpandableField<Settlement> InternalSettlement { get; set; }
        #endregion

        /// <summary>
        /// Details about the transaction for settlement reconciliation.
        /// </summary>
        [JsonProperty("settlement_details")]
        [STJS.JsonPropertyName("settlement_details")]
        public TransactionSettlementDetails SettlementDetails { get; set; }

        #region Expandable Token

        /// <summary>
        /// (ID of the Token)
        /// <a href="https://docs.stripe.com/api/issuing/tokens/object">Token</a> object used for
        /// this transaction. If a network token was not used for this transaction, this field will
        /// be null.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string TokenId
        {
            get => this.InternalToken?.Id;
            set => this.InternalToken = SetExpandableFieldId(value, this.InternalToken);
        }

        /// <summary>
        /// (Expanded)
        /// <a href="https://docs.stripe.com/api/issuing/tokens/object">Token</a> object used for
        /// this transaction. If a network token was not used for this transaction, this field will
        /// be null.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Token Token
        {
            get => this.InternalToken?.ExpandedObject;
            set => this.InternalToken = SetExpandableFieldObject(value, this.InternalToken);
        }

        [JsonProperty("token")]
        [JsonConverter(typeof(ExpandableFieldConverter<Token>))]
        [STJS.JsonPropertyName("token")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Token>))]
        internal ExpandableField<Token> InternalToken { get; set; }
        #endregion

        /// <summary>
        /// <a href="https://docs.stripe.com/api/treasury">Treasury</a> details related to this
        /// transaction if it was created on a
        /// [FinancialAccount](/docs/api/treasury/financial_accounts.
        /// </summary>
        [JsonProperty("treasury")]
        [STJS.JsonPropertyName("treasury")]
        public TransactionTreasury Treasury { get; set; }

        /// <summary>
        /// The nature of the transaction.
        /// One of: <c>capture</c>, or <c>refund</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// The digital wallet used for this transaction. One of <c>apple_pay</c>,
        /// <c>google_pay</c>, or <c>samsung_pay</c>.
        /// One of: <c>apple_pay</c>, <c>google_pay</c>, or <c>samsung_pay</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("wallet")]
        [STJS.JsonPropertyName("wallet")]
        public string Wallet { get; set; }
    }
}
