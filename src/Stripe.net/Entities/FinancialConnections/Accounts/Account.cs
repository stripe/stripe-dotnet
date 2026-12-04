// File generated from our OpenAPI spec
namespace Stripe.FinancialConnections
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A Financial Connections Account represents an account that exists outside of Stripe, to
    /// which you have been granted some degree of access.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Account : StripeEntity<Account>, IHasId, IHasObject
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
        /// The account holder that this account belongs to.
        /// </summary>
        [JsonProperty("account_holder")]
        [STJS.JsonPropertyName("account_holder")]
        public AccountAccountHolder AccountHolder { get; set; }

        /// <summary>
        /// Details about the account numbers.
        /// </summary>
        [JsonProperty("account_numbers")]
        [STJS.JsonPropertyName("account_numbers")]
        public List<AccountAccountNumber> AccountNumbers { get; set; }

        /// <summary>
        /// The ID of the Financial Connections Authorization this account belongs to.
        /// </summary>
        [JsonProperty("authorization")]
        [STJS.JsonPropertyName("authorization")]
        public string Authorization { get; set; }

        /// <summary>
        /// The most recent information about the account's balance.
        /// </summary>
        [JsonProperty("balance")]
        [STJS.JsonPropertyName("balance")]
        public AccountBalance Balance { get; set; }

        /// <summary>
        /// The state of the most recent attempt to refresh the account balance.
        /// </summary>
        [JsonProperty("balance_refresh")]
        [STJS.JsonPropertyName("balance_refresh")]
        public AccountBalanceRefresh BalanceRefresh { get; set; }

        /// <summary>
        /// The type of the account. Account category is further divided in <c>subcategory</c>.
        /// One of: <c>cash</c>, <c>credit</c>, <c>investment</c>, or <c>other</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("category")]
        [STJS.JsonPropertyName("category")]
        public string Category { get; set; }

        /// <summary>
        /// Per-taxonomy processing state for this account. One entry per subscribed taxonomy.
        /// </summary>
        [JsonProperty("classification_state")]
        [STJS.JsonPropertyName("classification_state")]
        public Dictionary<string, AccountClassificationState> ClassificationState { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// A human-readable name that has been assigned to this account, either by the account
        /// holder or by the institution.
        /// </summary>
        [JsonProperty("display_name")]
        [STJS.JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// The state of merchant name enrichment for this account.
        /// </summary>
        [JsonProperty("enrichment_state")]
        [STJS.JsonPropertyName("enrichment_state")]
        public AccountEnrichmentState EnrichmentState { get; set; }

        /// <summary>
        /// The state of the most recent attempt to refresh the account's inferred balance history.
        /// </summary>
        [JsonProperty("inferred_balances_refresh")]
        [STJS.JsonPropertyName("inferred_balances_refresh")]
        public AccountInferredBalancesRefresh InferredBalancesRefresh { get; set; }

        #region Expandable Institution

        /// <summary>
        /// (ID of the Institution)
        /// The ID of the Financial Connections Institution this account belongs to. Note that this
        /// relationship may sometimes change in rare circumstances (e.g. institution mergers).
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string InstitutionId
        {
            get => this.InternalInstitution?.Id;
            set => this.InternalInstitution = SetExpandableFieldId(value, this.InternalInstitution);
        }

        /// <summary>
        /// (Expanded)
        /// The ID of the Financial Connections Institution this account belongs to. Note that this
        /// relationship may sometimes change in rare circumstances (e.g. institution mergers).
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Institution Institution
        {
            get => this.InternalInstitution?.ExpandedObject;
            set => this.InternalInstitution = SetExpandableFieldObject(value, this.InternalInstitution);
        }

        [JsonProperty("institution")]
        [JsonConverter(typeof(ExpandableFieldConverter<Institution>))]
        [STJS.JsonPropertyName("institution")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Institution>))]
        internal ExpandableField<Institution> InternalInstitution { get; set; }
        #endregion

        /// <summary>
        /// The name of the institution that holds this account.
        /// </summary>
        [JsonProperty("institution_name")]
        [STJS.JsonPropertyName("institution_name")]
        public string InstitutionName { get; set; }

        /// <summary>
        /// The last 4 digits of the account number. If present, this will be 4 numeric characters.
        /// </summary>
        [JsonProperty("last4")]
        [STJS.JsonPropertyName("last4")]
        public string Last4 { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        #region Expandable Ownership

        /// <summary>
        /// (ID of the AccountOwnership)
        /// The ID of the <a
        /// href="https://docs.stripe.com/api/financial_connections/ownership">Financial Connections
        /// Account Ownership</a> object associated with this account.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string OwnershipId
        {
            get => this.InternalOwnership?.Id;
            set => this.InternalOwnership = SetExpandableFieldId(value, this.InternalOwnership);
        }

        /// <summary>
        /// (Expanded)
        /// The ID of the <a
        /// href="https://docs.stripe.com/api/financial_connections/ownership">Financial Connections
        /// Account Ownership</a> object associated with this account.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public AccountOwnership Ownership
        {
            get => this.InternalOwnership?.ExpandedObject;
            set => this.InternalOwnership = SetExpandableFieldObject(value, this.InternalOwnership);
        }

        [JsonProperty("ownership")]
        [JsonConverter(typeof(ExpandableFieldConverter<AccountOwnership>))]
        [STJS.JsonPropertyName("ownership")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<AccountOwnership>))]
        internal ExpandableField<AccountOwnership> InternalOwnership { get; set; }
        #endregion

        /// <summary>
        /// The state of the most recent attempt to refresh the account owners.
        /// </summary>
        [JsonProperty("ownership_refresh")]
        [STJS.JsonPropertyName("ownership_refresh")]
        public AccountOwnershipRefresh OwnershipRefresh { get; set; }

        /// <summary>
        /// The list of permissions granted by this account.
        /// One of: <c>balances</c>, <c>ownership</c>, <c>payment_method</c>, or
        /// <c>transactions</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("permissions")]
        [STJS.JsonPropertyName("permissions")]
        public List<string> Permissions { get; set; }

        /// <summary>
        /// The status of the link to the account.
        /// One of: <c>active</c>, <c>disconnected</c>, or <c>inactive</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonProperty("status_details")]
        [STJS.JsonPropertyName("status_details")]
        public AccountStatusDetails StatusDetails { get; set; }

        /// <summary>
        /// If <c>category</c> is <c>cash</c>, one of:.
        ///
        /// - <c>checking</c> - <c>savings</c> - <c>other</c>.
        ///
        /// If <c>category</c> is <c>credit</c>, one of:.
        ///
        /// - <c>mortgage</c> - <c>line_of_credit</c> - <c>credit_card</c> - <c>other</c>.
        ///
        /// If <c>category</c> is <c>investment</c> or <c>other</c>, this will be <c>other</c>.
        /// One of: <c>checking</c>, <c>credit_card</c>, <c>line_of_credit</c>, <c>mortgage</c>,
        /// <c>other</c>, or <c>savings</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("subcategory")]
        [STJS.JsonPropertyName("subcategory")]
        public string Subcategory { get; set; }

        /// <summary>
        /// The list of data refresh subscriptions requested on this account.
        /// One of: <c>balance</c>, <c>inferred_balances</c>, or <c>transactions</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("subscriptions")]
        [STJS.JsonPropertyName("subscriptions")]
        public List<string> Subscriptions { get; set; }

        /// <summary>
        /// The <a
        /// href="https://docs.stripe.com/api/payment_methods/object#payment_method_object-type">PaymentMethod
        /// type</a>(s) that can be created from this account.
        /// One of: <c>link</c>, or <c>us_bank_account</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("supported_payment_method_types")]
        [STJS.JsonPropertyName("supported_payment_method_types")]
        public List<string> SupportedPaymentMethodTypes { get; set; }

        /// <summary>
        /// The state of the most recent attempt to refresh the account transactions.
        /// </summary>
        [JsonProperty("transaction_refresh")]
        [STJS.JsonPropertyName("transaction_refresh")]
        public AccountTransactionRefresh TransactionRefresh { get; set; }
    }
}
