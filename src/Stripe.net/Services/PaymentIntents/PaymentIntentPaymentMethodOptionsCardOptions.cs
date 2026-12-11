// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentIntentPaymentMethodOptionsCardOptions : INestedOptions, IHasSetTracking
    {
        private string captureMethod;
        private string setupFutureUsage;
        private string statementDescriptorSuffixKana;
        private string statementDescriptorSuffixKanji;
        private PaymentIntentPaymentMethodOptionsCardStatementDetailsOptions statementDetails;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// Controls when funds are captured from the customer's account when <c>capture_method</c>
        /// is <c>automatic_delayed</c>.
        ///
        /// If omitted, funds are captured before the authorization expires.
        /// One of: <c>auth_expiry</c>, <c>end_of_day</c>, or <c>target_delay</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("capture_by")]
        [STJS.JsonPropertyName("capture_by")]
        public string CaptureBy { get; set; }

        /// <summary>
        /// The number of days or hours to delay the capture of the funds. You can set both days and
        /// hours as long as the total delay does not exceed 30 days.
        ///
        /// You can only set this if <c>capture_method</c> is <c>automatic_delayed</c> and
        /// <c>capture_by</c> is <c>target_delay</c>.
        /// </summary>
        [JsonProperty("capture_delay")]
        [STJS.JsonPropertyName("capture_delay")]
        public PaymentIntentPaymentMethodOptionsCardCaptureDelayOptions CaptureDelay { get; set; }

        /// <summary>
        /// Controls when the funds are captured from the customer's account.
        ///
        /// If provided, this parameter overrides the behavior of the top-level <a
        /// href="https://stripe.com/api/payment_intents/update#update_payment_intent-capture_method">capture_method</a>
        /// for this payment method type when finalizing the payment with this payment method type.
        ///
        /// If <c>capture_method</c> is already set on the PaymentIntent, providing an empty value
        /// for this parameter unsets the stored value for this payment method type.
        /// One of: <c>automatic_delayed</c>, or <c>manual</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("capture_method", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("capture_method")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string CaptureMethod
        {
            get => this.captureMethod;
            set
            {
                this.captureMethod = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// A single-use <c>cvc_update</c> Token that represents a card CVC value. When provided,
        /// the CVC value will be verified during the card payment attempt. This parameter can only
        /// be provided during confirmation.
        /// </summary>
        [JsonProperty("cvc_token")]
        [STJS.JsonPropertyName("cvc_token")]
        public string CvcToken { get; set; }

        /// <summary>
        /// Installment configuration for payments attempted on this PaymentIntent.
        ///
        /// For more information, see the <a
        /// href="https://docs.stripe.com/payments/installments">installments integration guide</a>.
        /// </summary>
        [JsonProperty("installments")]
        [STJS.JsonPropertyName("installments")]
        public PaymentIntentPaymentMethodOptionsCardInstallmentsOptions Installments { get; set; }

        /// <summary>
        /// Configuration options for setting up an eMandate for cards issued in India.
        /// </summary>
        [JsonProperty("mandate_options")]
        [STJS.JsonPropertyName("mandate_options")]
        public PaymentIntentPaymentMethodOptionsCardMandateOptionsOptions MandateOptions { get; set; }

        /// <summary>
        /// When specified, this parameter indicates that a transaction will be marked as MOTO (Mail
        /// Order Telephone Order) and thus out of scope for SCA. This parameter can only be
        /// provided during confirmation.
        /// </summary>
        [JsonProperty("moto")]
        [STJS.JsonPropertyName("moto")]
        public bool? Moto { get; set; }

        /// <summary>
        /// Selected network to process this PaymentIntent on. Depends on the available networks of
        /// the card attached to the PaymentIntent. Can be only set confirm-time.
        /// One of: <c>amex</c>, <c>cartes_bancaires</c>, <c>diners</c>, <c>discover</c>,
        /// <c>eftpos_au</c>, <c>girocard</c>, <c>interac</c>, <c>jcb</c>, <c>link</c>,
        /// <c>mastercard</c>, <c>unionpay</c>, <c>unknown</c>, or <c>visa</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("network")]
        [STJS.JsonPropertyName("network")]
        public string Network { get; set; }

        /// <summary>
        /// Network Token specific transaction options.
        /// </summary>
        [JsonProperty("network_token")]
        [STJS.JsonPropertyName("network_token")]
        public PaymentIntentPaymentMethodOptionsCardNetworkTokenOptions NetworkToken { get; set; }

        /// <summary>
        /// Payment details for payment method specific funding fields.
        /// </summary>
        [JsonProperty("payment_details")]
        [STJS.JsonPropertyName("payment_details")]
        public PaymentIntentPaymentMethodOptionsCardPaymentDetailsOptions PaymentDetails { get; set; }

        /// <summary>
        /// Controls whether Stripe may synchronously request a real-time card account update on
        /// this confirmation. Use <c>if_available</c> to allow the update and <c>never</c> to opt
        /// out. Defaults to <c>if_available</c> when omitted. Only valid on confirmation; does not
        /// affect batch Card Account Updater.
        /// One of: <c>if_available</c>, or <c>never</c>.
        /// </summary>
        [JsonProperty("request_card_account_update")]
        [STJS.JsonPropertyName("request_card_account_update")]
        public string RequestCardAccountUpdate { get; set; }

        /// <summary>
        /// Request ability to <a
        /// href="https://docs.stripe.com/payments/decremental-authorization">decrement the
        /// authorization</a> for this PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_decremental_authorization")]
        [STJS.JsonPropertyName("request_decremental_authorization")]
        public string RequestDecrementalAuthorization { get; set; }

        /// <summary>
        /// Request ability to <a
        /// href="https://docs.stripe.com/payments/extended-authorization">capture beyond the
        /// standard authorization validity window</a> for this PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_extended_authorization")]
        [STJS.JsonPropertyName("request_extended_authorization")]
        public string RequestExtendedAuthorization { get; set; }

        /// <summary>
        /// Request ability to <a
        /// href="https://docs.stripe.com/payments/incremental-authorization">increment the
        /// authorization</a> for this PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_incremental_authorization")]
        [STJS.JsonPropertyName("request_incremental_authorization")]
        public string RequestIncrementalAuthorization { get; set; }

        /// <summary>
        /// Request ability to make <a href="https://docs.stripe.com/payments/multicapture">multiple
        /// captures</a> for this PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_multicapture")]
        [STJS.JsonPropertyName("request_multicapture")]
        public string RequestMulticapture { get; set; }

        /// <summary>
        /// Request ability to <a
        /// href="https://docs.stripe.com/payments/overcapture">overcapture</a> for this
        /// PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_overcapture")]
        [STJS.JsonPropertyName("request_overcapture")]
        public string RequestOvercapture { get; set; }

        /// <summary>
        /// Request partial authorization on this PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_partial_authorization")]
        [STJS.JsonPropertyName("request_partial_authorization")]
        public string RequestPartialAuthorization { get; set; }

        /// <summary>
        /// Request ability to <a
        /// href="https://docs.stripe.com/payments/reauthorization">reauthorize</a> for this
        /// PaymentIntent.
        /// One of: <c>if_available</c>, or <c>never</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_reauthorization")]
        [STJS.JsonPropertyName("request_reauthorization")]
        public string RequestReauthorization { get; set; }

        /// <summary>
        /// We strongly recommend that you rely on our SCA Engine to automatically prompt your
        /// customers for authentication based on risk level and <a
        /// href="https://docs.stripe.com/strong-customer-authentication">other requirements</a>.
        /// However, if you wish to request 3D Secure based on logic from your own fraud engine,
        /// provide this option. If not provided, this value defaults to <c>automatic</c>. Read our
        /// guide on <a
        /// href="https://docs.stripe.com/payments/3d-secure/authentication-flow#manual-three-ds">manually
        /// requesting 3D Secure</a> for more information on how this configuration interacts with
        /// Radar and our SCA Engine.
        /// One of: <c>any</c>, <c>automatic</c>, or <c>challenge</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("request_three_d_secure")]
        [STJS.JsonPropertyName("request_three_d_secure")]
        public string RequestThreeDSecure { get; set; }

        /// <summary>
        /// When enabled, using a card that is attached to a customer will require the CVC to be
        /// provided again (i.e. using the cvc_token parameter).
        /// </summary>
        [JsonProperty("require_cvc_recollection")]
        [STJS.JsonPropertyName("require_cvc_recollection")]
        public bool? RequireCvcRecollection { get; set; }

        /// <summary>
        /// Set to indicate the future transaction type usage for the card being set up.
        /// One of: <c>installment</c>, <c>recurring</c>, or <c>unscheduled</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("setup_credential_usage")]
        [STJS.JsonPropertyName("setup_credential_usage")]
        public string SetupCredentialUsage { get; set; }

        /// <summary>
        /// Indicates that you intend to make future payments with this PaymentIntent's payment
        /// method.
        ///
        /// If you provide a Customer with the PaymentIntent, you can use this parameter to <a
        /// href="https://stripe.com/payments/save-during-payment">attach the payment method</a> to
        /// the Customer after the PaymentIntent is confirmed and the customer completes any
        /// required actions. If you don't provide a Customer, you can still <a
        /// href="https://stripe.com/api/payment_methods/attach">attach</a> the payment method to a
        /// Customer after the transaction completes.
        ///
        /// If the payment method is <c>card_present</c> and isn't a digital wallet, Stripe creates
        /// and attaches a <a
        /// href="https://stripe.com/api/charges/object#charge_object-payment_method_details-card_present-generated_card">generated_card</a>
        /// payment method representing the card to the Customer instead.
        ///
        /// When processing card payments, Stripe uses <c>setup_future_usage</c> to help you comply
        /// with regional legislation and network rules, such as <a
        /// href="https://stripe.com/strong-customer-authentication">SCA</a>.
        ///
        /// If you've already set <c>setup_future_usage</c> and you're performing a request using a
        /// publishable key, you can only update the value from <c>on_session</c> to
        /// <c>off_session</c>.
        /// One of: <c>none</c>, <c>off_session</c>, or <c>on_session</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("setup_future_usage", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("setup_future_usage")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string SetupFutureUsage
        {
            get => this.setupFutureUsage;
            set
            {
                this.setupFutureUsage = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Provides information about a card payment that customers see on their statements.
        /// Concatenated with the Kana prefix (shortened Kana descriptor) or Kana statement
        /// descriptor that’s set on the account to form the complete statement descriptor. Maximum
        /// 22 characters. On card statements, the <em>concatenation</em> of both prefix and suffix
        /// (including separators) will appear truncated to 22 characters.
        /// </summary>
        [JsonProperty("statement_descriptor_suffix_kana", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("statement_descriptor_suffix_kana")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string StatementDescriptorSuffixKana
        {
            get => this.statementDescriptorSuffixKana;
            set
            {
                this.statementDescriptorSuffixKana = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Provides information about a card payment that customers see on their statements.
        /// Concatenated with the Kanji prefix (shortened Kanji descriptor) or Kanji statement
        /// descriptor that’s set on the account to form the complete statement descriptor. Maximum
        /// 17 characters. On card statements, the <em>concatenation</em> of both prefix and suffix
        /// (including separators) will appear truncated to 17 characters.
        /// </summary>
        [JsonProperty("statement_descriptor_suffix_kanji", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("statement_descriptor_suffix_kanji")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string StatementDescriptorSuffixKanji
        {
            get => this.statementDescriptorSuffixKanji;
            set
            {
                this.statementDescriptorSuffixKanji = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Statement details for this payment intent. You can use this to override the merchant
        /// details shown on your customers' statements.
        /// </summary>
        [JsonProperty("statement_details", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("statement_details")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public PaymentIntentPaymentMethodOptionsCardStatementDetailsOptions StatementDetails
        {
            get => this.statementDetails;
            set
            {
                this.statementDetails = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Use this parameter in scenarios where you collect card details and <a
        /// href="https://stripe.com/docs/payments/cards/charging-saved-cards">charge them
        /// later</a>.
        ///
        /// When making an off session payment with a previously saved card (that was saved with a
        /// SetupIntent or with a PaymentIntent with <c>setup_future_usage</c>), set this parameter
        /// to indicate the type of transaction.
        ///
        /// You can set this parameter at any time before or during PaymentIntent confirmation, and
        /// confirm this PaymentIntent with <c>off_session=true</c>.
        ///
        /// Note that this parameter is currently unsupported with the <c>setup_future_usage</c>
        /// parameter.
        /// One of: <c>installment</c>, <c>recurring</c>, or <c>unscheduled</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("stored_credential_usage")]
        [STJS.JsonPropertyName("stored_credential_usage")]
        public string StoredCredentialUsage { get; set; }

        /// <summary>
        /// If 3D Secure authentication was performed with a third-party provider, the
        /// authentication details to use for this payment.
        /// </summary>
        [JsonProperty("three_d_secure")]
        [STJS.JsonPropertyName("three_d_secure")]
        public PaymentIntentPaymentMethodOptionsCardThreeDSecureOptions ThreeDSecure { get; set; }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
