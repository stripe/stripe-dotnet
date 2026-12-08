// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A SetupIntent guides you through the process of setting up and saving a customer's
    /// payment credentials for future payments. For example, you can use a SetupIntent to set
    /// up and save your customer's card without immediately collecting a payment. Later, you
    /// can use <a href="https://docs.stripe.com/api#payment_intents">PaymentIntents</a> to
    /// drive the payment flow.
    ///
    /// Create a SetupIntent when you're ready to collect your customer's payment credentials.
    /// Don't maintain long-lived, unconfirmed SetupIntents because they might not be valid. The
    /// SetupIntent transitions through multiple <a
    /// href="https://docs.stripe.com/payments/intents#intent-statuses">statuses</a> as it
    /// guides you through the setup process.
    ///
    /// Successful SetupIntents result in payment credentials that are optimized for future
    /// payments. For example, cardholders in <a
    /// href="https://stripe.com/guides/strong-customer-authentication">certain regions</a>
    /// might need to be run through <a
    /// href="https://docs.stripe.com/strong-customer-authentication">Strong Customer
    /// Authentication</a> during payment method collection to streamline later <a
    /// href="https://docs.stripe.com/payments/setup-intents">off-session payments</a>. If you
    /// use the SetupIntent with a <a
    /// href="https://docs.stripe.com/api#setup_intent_object-customer">Customer</a>, it
    /// automatically attaches the resulting payment method to that Customer after successful
    /// setup. We recommend using SetupIntents or <a
    /// href="https://docs.stripe.com/api#payment_intent_object-setup_future_usage">setup_future_usage</a>
    /// on PaymentIntents to save payment methods to prevent saving invalid or unoptimized
    /// payment methods.
    ///
    /// By using SetupIntents, you can reduce friction for your customers, even as regulations
    /// change over time.
    ///
    /// Related guide: <a href="https://docs.stripe.com/payments/setup-intents">Setup Intents
    /// API</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class SetupIntent : StripeEntity<SetupIntent>, IHasId, IHasMetadata, IHasObject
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
        /// The list of payment method types to allow for this SetupIntent. Stripe will only use
        /// methods in this list when determining the payment methods to offer.
        /// One of: <c>acss_debit</c>, <c>aeon_pay</c>, <c>affirm</c>, <c>afterpay_clearpay</c>,
        /// <c>alipay</c>, <c>alma</c>, <c>amazon_pay</c>, <c>au_becs_debit</c>, <c>au_pay</c>,
        /// <c>bacs_debit</c>, <c>bancontact</c>, <c>billie</c>, <c>bizum</c>, <c>blik</c>,
        /// <c>boku_promptpay</c>, <c>boleto</c>, <c>capchase_pay</c>, <c>card</c>,
        /// <c>card_present</c>, <c>carecredit</c>, <c>cashapp</c>, <c>check_scan</c>,
        /// <c>click_to_pay</c>, <c>crypto</c>, <c>customer_balance</c>, <c>dbarai</c>,
        /// <c>demo_pay</c>, <c>duitnow</c>, <c>dummy_auth_push</c>, <c>dummy_passthrough_card</c>,
        /// <c>edenred</c>, <c>eps</c>, <c>fpx</c>, <c>gcash</c>, <c>getbalance</c>, <c>getflex</c>,
        /// <c>gift_card</c>, <c>giropay</c>, <c>gopay</c>, <c>grabpay</c>, <c>id_bank_transfer</c>,
        /// <c>ideal</c>, <c>interac_present</c>, <c>kakao_pay</c>, <c>klarna</c>, <c>knet</c>,
        /// <c>konbini</c>, <c>kr_card</c>, <c>kr_market</c>, <c>kriya</c>, <c>link</c>,
        /// <c>mb_way</c>, <c>merpay</c>, <c>mobilepay</c>, <c>momo</c>, <c>mondu</c>,
        /// <c>multibanco</c>, <c>naver_pay</c>, <c>netbanking</c>, <c>ng_bank</c>,
        /// <c>ng_bank_transfer</c>, <c>ng_card</c>, <c>ng_market</c>, <c>ng_ussd</c>,
        /// <c>ng_wallet</c>, <c>nz_bank_account</c>, <c>octopus</c>, <c>oxxo</c>, <c>p24</c>,
        /// <c>paper_check</c>, <c>pay_by_bank</c>, <c>payco</c>, <c>paynow</c>, <c>paypal</c>,
        /// <c>paypay</c>, <c>payto</c>, <c>pix</c>, <c>promptpay</c>, <c>qris</c>,
        /// <c>rakuten_pay</c>, <c>rechnung</c>, <c>revolut_pay</c>, <c>samsung_pay</c>,
        /// <c>satispay</c>, <c>scalapay</c>, <c>sepa_debit</c>, <c>sequra</c>, <c>sezzle</c>,
        /// <c>shop_pay</c>, <c>shopeepay</c>, <c>sofort</c>, <c>south_korea_market</c>,
        /// <c>stripe_balance</c>, <c>sunbit</c>, <c>swish</c>, <c>tamara</c>, <c>test_pay</c>,
        /// <c>toss_pay</c>, <c>touch_n_go</c>, <c>truemoney</c>, <c>twint</c>, <c>upi</c>,
        /// <c>us_bank_account</c>, <c>us_cash_voucher</c>, <c>vipps</c>, <c>wechat_pay</c>,
        /// <c>wero</c>, or <c>zip</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("allowed_payment_method_types")]
        [STJS.JsonPropertyName("allowed_payment_method_types")]
        public List<string> AllowedPaymentMethodTypes { get; set; }

        #region Expandable Application

        /// <summary>
        /// (ID of the Application)
        /// ID of the Connect application that created the SetupIntent.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string ApplicationId
        {
            get => this.InternalApplication?.Id;
            set => this.InternalApplication = SetExpandableFieldId(value, this.InternalApplication);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the Connect application that created the SetupIntent.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Application Application
        {
            get => this.InternalApplication?.ExpandedObject;
            set => this.InternalApplication = SetExpandableFieldObject(value, this.InternalApplication);
        }

        [JsonProperty("application")]
        [JsonConverter(typeof(ExpandableFieldConverter<Application>))]
        [STJS.JsonPropertyName("application")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Application>))]
        internal ExpandableField<Application> InternalApplication { get; set; }
        #endregion

        /// <summary>
        /// If present, the SetupIntent's payment method will be attached to the in-context Stripe
        /// Account.
        ///
        /// It can only be used for this Stripe Account’s own money movement flows like
        /// InboundTransfer and OutboundTransfers. It cannot be set to true when setting up a
        /// PaymentMethod for a Customer, and defaults to false when attaching a PaymentMethod to a
        /// Customer.
        /// </summary>
        [JsonProperty("attach_to_self")]
        [STJS.JsonPropertyName("attach_to_self")]
        public bool AttachToSelf { get; set; }

        /// <summary>
        /// Settings for dynamic payment methods compatible with this Setup Intent.
        /// </summary>
        [JsonProperty("automatic_payment_methods")]
        [STJS.JsonPropertyName("automatic_payment_methods")]
        public SetupIntentAutomaticPaymentMethods AutomaticPaymentMethods { get; set; }

        /// <summary>
        /// Reason for cancellation of this SetupIntent, one of <c>abandoned</c>,
        /// <c>requested_by_customer</c>, or <c>duplicate</c>.
        /// One of: <c>abandoned</c>, <c>duplicate</c>, or <c>requested_by_customer</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("cancellation_reason")]
        [STJS.JsonPropertyName("cancellation_reason")]
        public string CancellationReason { get; set; }

        /// <summary>
        /// The client secret of this SetupIntent. Used for client-side retrieval using a
        /// publishable key.
        ///
        /// The client secret can be used to complete payment setup from your frontend. It should
        /// not be stored, logged, or exposed to anyone other than the customer. Make sure that you
        /// have TLS enabled on any page that includes the client secret.
        /// </summary>
        [JsonProperty("client_secret")]
        [STJS.JsonPropertyName("client_secret")]
        public string ClientSecret { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        #region Expandable Customer

        /// <summary>
        /// (ID of the Customer)
        /// ID of the Customer this SetupIntent belongs to, if one exists.
        ///
        /// If present, the SetupIntent's payment method will be attached to the Customer on
        /// successful setup. Payment methods attached to other Customers cannot be used with this
        /// SetupIntent.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CustomerId
        {
            get => this.InternalCustomer?.Id;
            set => this.InternalCustomer = SetExpandableFieldId(value, this.InternalCustomer);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the Customer this SetupIntent belongs to, if one exists.
        ///
        /// If present, the SetupIntent's payment method will be attached to the Customer on
        /// successful setup. Payment methods attached to other Customers cannot be used with this
        /// SetupIntent.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Customer Customer
        {
            get => this.InternalCustomer?.ExpandedObject;
            set => this.InternalCustomer = SetExpandableFieldObject(value, this.InternalCustomer);
        }

        [JsonProperty("customer")]
        [JsonConverter(typeof(ExpandableFieldConverter<Customer>))]
        [STJS.JsonPropertyName("customer")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Customer>))]
        internal ExpandableField<Customer> InternalCustomer { get; set; }
        #endregion

        /// <summary>
        /// ID of the Account this SetupIntent belongs to, if one exists.
        ///
        /// If present, the SetupIntent's payment method will be attached to the Account on
        /// successful setup. Payment methods attached to other Accounts cannot be used with this
        /// SetupIntent.
        /// </summary>
        [JsonProperty("customer_account")]
        [STJS.JsonPropertyName("customer_account")]
        public string CustomerAccount { get; set; }

        /// <summary>
        /// An arbitrary string attached to the object. Often useful for displaying to users.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Payment method types that are excluded from this SetupIntent.
        /// One of: <c>acss_debit</c>, <c>aeon_pay</c>, <c>affirm</c>, <c>afterpay_clearpay</c>,
        /// <c>alipay</c>, <c>alma</c>, <c>amazon_pay</c>, <c>au_becs_debit</c>, <c>au_pay</c>,
        /// <c>bacs_debit</c>, <c>bancontact</c>, <c>billie</c>, <c>bizum</c>, <c>blik</c>,
        /// <c>boleto</c>, <c>card</c>, <c>carecredit</c>, <c>cashapp</c>, <c>crypto</c>,
        /// <c>customer_balance</c>, <c>dbarai</c>, <c>eps</c>, <c>fpx</c>, <c>getflex</c>,
        /// <c>gift_card</c>, <c>giropay</c>, <c>gopay</c>, <c>grabpay</c>, <c>id_bank_transfer</c>,
        /// <c>ideal</c>, <c>kakao_pay</c>, <c>klarna</c>, <c>konbini</c>, <c>kr_card</c>,
        /// <c>mb_way</c>, <c>merpay</c>, <c>mobilepay</c>, <c>multibanco</c>, <c>naver_pay</c>,
        /// <c>nz_bank_account</c>, <c>oxxo</c>, <c>p24</c>, <c>pay_by_bank</c>, <c>payco</c>,
        /// <c>paynow</c>, <c>paypal</c>, <c>paypay</c>, <c>payto</c>, <c>pix</c>, <c>promptpay</c>,
        /// <c>qris</c>, <c>rakuten_pay</c>, <c>rechnung</c>, <c>revolut_pay</c>,
        /// <c>samsung_pay</c>, <c>satispay</c>, <c>scalapay</c>, <c>sepa_debit</c>, <c>sequra</c>,
        /// <c>sezzle</c>, <c>shopeepay</c>, <c>sofort</c>, <c>stripe_balance</c>, <c>sunbit</c>,
        /// <c>swish</c>, <c>tamara</c>, <c>toss_pay</c>, <c>twint</c>, <c>upi</c>,
        /// <c>us_bank_account</c>, <c>vipps</c>, <c>wechat_pay</c>, or <c>zip</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("excluded_payment_method_types")]
        [STJS.JsonPropertyName("excluded_payment_method_types")]
        public List<string> ExcludedPaymentMethodTypes { get; set; }

        /// <summary>
        /// Indicates the directions of money movement for which this payment method is intended to
        /// be used.
        ///
        /// Include <c>inbound</c> if you intend to use the payment method as the origin to pull
        /// funds from. Include <c>outbound</c> if you intend to use the payment method as the
        /// destination to send funds to. You can include both if you intend to use the payment
        /// method for both purposes.
        /// One of: <c>inbound</c>, or <c>outbound</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("flow_directions")]
        [STJS.JsonPropertyName("flow_directions")]
        public List<string> FlowDirections { get; set; }

        /// <summary>
        /// The error encountered in the previous SetupIntent confirmation.
        /// </summary>
        [JsonProperty("last_setup_error")]
        [STJS.JsonPropertyName("last_setup_error")]
        public StripeError LastSetupError { get; set; }

        #region Expandable LatestAttempt

        /// <summary>
        /// (ID of the SetupAttempt)
        /// The most recent SetupAttempt for this SetupIntent.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string LatestAttemptId
        {
            get => this.InternalLatestAttempt?.Id;
            set => this.InternalLatestAttempt = SetExpandableFieldId(value, this.InternalLatestAttempt);
        }

        /// <summary>
        /// (Expanded)
        /// The most recent SetupAttempt for this SetupIntent.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public SetupAttempt LatestAttempt
        {
            get => this.InternalLatestAttempt?.ExpandedObject;
            set => this.InternalLatestAttempt = SetExpandableFieldObject(value, this.InternalLatestAttempt);
        }

        [JsonProperty("latest_attempt")]
        [JsonConverter(typeof(ExpandableFieldConverter<SetupAttempt>))]
        [STJS.JsonPropertyName("latest_attempt")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<SetupAttempt>))]
        internal ExpandableField<SetupAttempt> InternalLatestAttempt { get; set; }
        #endregion

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        [JsonProperty("managed_payments")]
        [STJS.JsonPropertyName("managed_payments")]
        public SetupIntentManagedPayments ManagedPayments { get; set; }

        #region Expandable Mandate

        /// <summary>
        /// (ID of the Mandate)
        /// ID of the multi use Mandate generated by the SetupIntent.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string MandateId
        {
            get => this.InternalMandate?.Id;
            set => this.InternalMandate = SetExpandableFieldId(value, this.InternalMandate);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the multi use Mandate generated by the SetupIntent.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Mandate Mandate
        {
            get => this.InternalMandate?.ExpandedObject;
            set => this.InternalMandate = SetExpandableFieldObject(value, this.InternalMandate);
        }

        [JsonProperty("mandate")]
        [JsonConverter(typeof(ExpandableFieldConverter<Mandate>))]
        [STJS.JsonPropertyName("mandate")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Mandate>))]
        internal ExpandableField<Mandate> InternalMandate { get; set; }
        #endregion

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// If present, this property tells you what actions you need to take in order for your
        /// customer to continue payment setup.
        /// </summary>
        [JsonProperty("next_action")]
        [STJS.JsonPropertyName("next_action")]
        public SetupIntentNextAction NextAction { get; set; }

        #region Expandable OnBehalfOf

        /// <summary>
        /// (ID of the Account)
        /// The account (if any) for which the setup is intended.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string OnBehalfOfId
        {
            get => this.InternalOnBehalfOf?.Id;
            set => this.InternalOnBehalfOf = SetExpandableFieldId(value, this.InternalOnBehalfOf);
        }

        /// <summary>
        /// (Expanded)
        /// The account (if any) for which the setup is intended.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Account OnBehalfOf
        {
            get => this.InternalOnBehalfOf?.ExpandedObject;
            set => this.InternalOnBehalfOf = SetExpandableFieldObject(value, this.InternalOnBehalfOf);
        }

        [JsonProperty("on_behalf_of")]
        [JsonConverter(typeof(ExpandableFieldConverter<Account>))]
        [STJS.JsonPropertyName("on_behalf_of")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Account>))]
        internal ExpandableField<Account> InternalOnBehalfOf { get; set; }
        #endregion

        #region Expandable PaymentMethod

        /// <summary>
        /// (ID of the PaymentMethod)
        /// ID of the payment method used with this SetupIntent. If the payment method is
        /// <c>card_present</c> and isn't a digital wallet, then the <a
        /// href="https://docs.stripe.com/api/setup_attempts/object#setup_attempt_object-payment_method_details-card_present-generated_card">generated_card</a>
        /// associated with the <c>latest_attempt</c> is attached to the Customer instead.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PaymentMethodId
        {
            get => this.InternalPaymentMethod?.Id;
            set => this.InternalPaymentMethod = SetExpandableFieldId(value, this.InternalPaymentMethod);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the payment method used with this SetupIntent. If the payment method is
        /// <c>card_present</c> and isn't a digital wallet, then the <a
        /// href="https://docs.stripe.com/api/setup_attempts/object#setup_attempt_object-payment_method_details-card_present-generated_card">generated_card</a>
        /// associated with the <c>latest_attempt</c> is attached to the Customer instead.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PaymentMethod PaymentMethod
        {
            get => this.InternalPaymentMethod?.ExpandedObject;
            set => this.InternalPaymentMethod = SetExpandableFieldObject(value, this.InternalPaymentMethod);
        }

        [JsonProperty("payment_method")]
        [JsonConverter(typeof(ExpandableFieldConverter<PaymentMethod>))]
        [STJS.JsonPropertyName("payment_method")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PaymentMethod>))]
        internal ExpandableField<PaymentMethod> InternalPaymentMethod { get; set; }
        #endregion

        /// <summary>
        /// Information about the <a
        /// href="https://docs.stripe.com/api/payment_method_configurations">payment method
        /// configuration</a> used for this Setup Intent.
        /// </summary>
        [JsonProperty("payment_method_configuration_details")]
        [STJS.JsonPropertyName("payment_method_configuration_details")]
        public SetupIntentPaymentMethodConfigurationDetails PaymentMethodConfigurationDetails { get; set; }

        /// <summary>
        /// Payment method-specific configuration for this SetupIntent.
        /// </summary>
        [JsonProperty("payment_method_options")]
        [STJS.JsonPropertyName("payment_method_options")]
        public SetupIntentPaymentMethodOptions PaymentMethodOptions { get; set; }

        /// <summary>
        /// The list of payment method types (e.g. card) that this SetupIntent is allowed to set up.
        /// A list of valid payment method types can be found <a
        /// href="https://docs.stripe.com/api/payment_methods/object#payment_method_object-type">here</a>.
        /// </summary>
        [JsonProperty("payment_method_types")]
        [STJS.JsonPropertyName("payment_method_types")]
        public List<string> PaymentMethodTypes { get; set; }

        /// <summary>
        /// Options to configure Radar.
        /// </summary>
        [JsonProperty("radar_options")]
        [STJS.JsonPropertyName("radar_options")]
        public SetupIntentRadarOptions RadarOptions { get; set; }

        /// <summary>
        /// Redaction status of this SetupIntent. If the SetupIntent isn't redacted, this field is
        /// null.
        /// </summary>
        [JsonProperty("redaction")]
        [STJS.JsonPropertyName("redaction")]
        public SetupIntentRedaction Redaction { get; set; }

        [JsonProperty("setup_details")]
        [STJS.JsonPropertyName("setup_details")]
        public SetupIntentSetupDetails SetupDetails { get; set; }

        #region Expandable SingleUseMandate

        /// <summary>
        /// (ID of the Mandate)
        /// ID of the single_use Mandate generated by the SetupIntent.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string SingleUseMandateId
        {
            get => this.InternalSingleUseMandate?.Id;
            set => this.InternalSingleUseMandate = SetExpandableFieldId(value, this.InternalSingleUseMandate);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the single_use Mandate generated by the SetupIntent.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Mandate SingleUseMandate
        {
            get => this.InternalSingleUseMandate?.ExpandedObject;
            set => this.InternalSingleUseMandate = SetExpandableFieldObject(value, this.InternalSingleUseMandate);
        }

        [JsonProperty("single_use_mandate")]
        [JsonConverter(typeof(ExpandableFieldConverter<Mandate>))]
        [STJS.JsonPropertyName("single_use_mandate")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Mandate>))]
        internal ExpandableField<Mandate> InternalSingleUseMandate { get; set; }
        #endregion

        /// <summary>
        /// <a href="https://docs.stripe.com/payments/intents#intent-statuses">Status</a> of this
        /// SetupIntent, one of <c>requires_payment_method</c>, <c>requires_confirmation</c>,
        /// <c>requires_action</c>, <c>processing</c>, <c>canceled</c>, or <c>succeeded</c>.
        /// One of: <c>canceled</c>, <c>processing</c>, <c>requires_action</c>,
        /// <c>requires_confirmation</c>, <c>requires_payment_method</c>, or <c>succeeded</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Indicates how the payment method is intended to be used in the future.
        ///
        /// Use <c>on_session</c> if you intend to only reuse the payment method when the customer
        /// is in your checkout flow. Use <c>off_session</c> if your customer may or may not be in
        /// your checkout flow. If not provided, this value defaults to <c>off_session</c>.
        /// </summary>
        [JsonProperty("usage")]
        [STJS.JsonPropertyName("usage")]
        public string Usage { get; set; }
    }
}
