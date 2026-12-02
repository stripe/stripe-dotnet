// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentIntentPaymentMethodOptionsCard : StripeEntity<PaymentIntentPaymentMethodOptionsCard>
    {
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

        [JsonProperty("capture_delay")]
        [STJS.JsonPropertyName("capture_delay")]
        public PaymentIntentPaymentMethodOptionsCardCaptureDelay CaptureDelay { get; set; }

        /// <summary>
        /// Controls when the funds will be captured from the customer's account.
        /// One of: <c>automatic_delayed</c>, or <c>manual</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("capture_method")]
        [STJS.JsonPropertyName("capture_method")]
        public string CaptureMethod { get; set; }

        /// <summary>
        /// Installment details for this payment.
        ///
        /// For more information, see the <a
        /// href="https://docs.stripe.com/payments/installments">installments integration guide</a>.
        /// </summary>
        [JsonProperty("installments")]
        [STJS.JsonPropertyName("installments")]
        public PaymentIntentPaymentMethodOptionsCardInstallments Installments { get; set; }

        /// <summary>
        /// Configuration options for setting up an eMandate for cards issued in India.
        /// </summary>
        [JsonProperty("mandate_options")]
        [STJS.JsonPropertyName("mandate_options")]
        public PaymentIntentPaymentMethodOptionsCardMandateOptions MandateOptions { get; set; }

        /// <summary>
        /// Requested network to process this payment intent on. Depends on the available networks
        /// of the card attached to the payment intent. Can only be set at confirm-time. Adhered on
        /// a best-effort basis and doesn’t guarantee that the payment will process on the requested
        /// network.
        /// One of: <c>amex</c>, <c>cartes_bancaires</c>, <c>diners</c>, <c>discover</c>,
        /// <c>eftpos_au</c>, <c>girocard</c>, <c>interac</c>, <c>jcb</c>, <c>link</c>,
        /// <c>mastercard</c>, <c>unionpay</c>, <c>unknown</c>, or <c>visa</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("network")]
        [STJS.JsonPropertyName("network")]
        public string Network { get; set; }

        [JsonProperty("payment_details")]
        [STJS.JsonPropertyName("payment_details")]
        public PaymentIntentPaymentMethodOptionsCardPaymentDetails PaymentDetails { get; set; }

        /// <summary>
        /// Indicates whether Stripe may synchronously request a real-time card account update for
        /// this confirmation. <c>if_available</c> allows the update; <c>never</c> opts out.
        /// Defaults to <c>if_available</c> and is omitted from the response unless explicitly set
        /// on this confirmation. This does not affect batch Card Account Updater.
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
        public bool RequireCvcRecollection { get; set; }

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
        /// One of: <c>none</c>, <c>off_session</c>, or <c>on_session</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("setup_future_usage")]
        [STJS.JsonPropertyName("setup_future_usage")]
        public string SetupFutureUsage { get; set; }

        /// <summary>
        /// Provides information about a card payment that customers see on their statements.
        /// Concatenated with the Kana prefix (shortened Kana descriptor) or Kana statement
        /// descriptor that’s set on the account to form the complete statement descriptor. Maximum
        /// 22 characters. On card statements, the <em>concatenation</em> of both prefix and suffix
        /// (including separators) will appear truncated to 22 characters.
        /// </summary>
        [JsonProperty("statement_descriptor_suffix_kana")]
        [STJS.JsonPropertyName("statement_descriptor_suffix_kana")]
        public string StatementDescriptorSuffixKana { get; set; }

        /// <summary>
        /// Provides information about a card payment that customers see on their statements.
        /// Concatenated with the Kanji prefix (shortened Kanji descriptor) or Kanji statement
        /// descriptor that’s set on the account to form the complete statement descriptor. Maximum
        /// 17 characters. On card statements, the <em>concatenation</em> of both prefix and suffix
        /// (including separators) will appear truncated to 17 characters.
        /// </summary>
        [JsonProperty("statement_descriptor_suffix_kanji")]
        [STJS.JsonPropertyName("statement_descriptor_suffix_kanji")]
        public string StatementDescriptorSuffixKanji { get; set; }

        [JsonProperty("statement_details")]
        [STJS.JsonPropertyName("statement_details")]
        public PaymentIntentPaymentMethodOptionsCardStatementDetails StatementDetails { get; set; }

        /// <summary>
        /// Selected usage to indicate the transaction type of the off-session payment.
        /// One of: <c>installment</c>, <c>recurring</c>, or <c>unscheduled</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("stored_credential_usage")]
        [STJS.JsonPropertyName("stored_credential_usage")]
        public string StoredCredentialUsage { get; set; }
    }
}
