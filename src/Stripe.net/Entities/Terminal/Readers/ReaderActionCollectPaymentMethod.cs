// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderActionCollectPaymentMethod : StripeEntity<ReaderActionCollectPaymentMethod>
    {
        /// <summary>
        /// Account the payment intent belongs to.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// Represents a per-transaction override of a reader configuration.
        /// </summary>
        [JsonProperty("collect_config")]
        [STJS.JsonPropertyName("collect_config")]
        public ReaderActionCollectPaymentMethodCollectConfig CollectConfig { get; set; }

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        #region Expandable PaymentIntent

        /// <summary>
        /// (ID of the PaymentIntent)
        /// Most recent PaymentIntent processed by the reader.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PaymentIntentId
        {
            get => this.InternalPaymentIntent?.Id;
            set => this.InternalPaymentIntent = SetExpandableFieldId(value, this.InternalPaymentIntent);
        }

        /// <summary>
        /// (Expanded)
        /// Most recent PaymentIntent processed by the reader.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PaymentIntent PaymentIntent
        {
            get => this.InternalPaymentIntent?.ExpandedObject;
            set => this.InternalPaymentIntent = SetExpandableFieldObject(value, this.InternalPaymentIntent);
        }

        [JsonProperty("payment_intent")]
        [JsonConverter(typeof(ExpandableFieldConverter<PaymentIntent>))]
        [STJS.JsonPropertyName("payment_intent")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PaymentIntent>))]
        internal ExpandableField<PaymentIntent> InternalPaymentIntent { get; set; }
        #endregion

        /// <summary>
        /// PaymentMethod objects represent your customer's payment instruments. You can use them
        /// with <a href="https://docs.stripe.com/payments/payment-intents">PaymentIntents</a> to
        /// collect payments or save them to Customer objects to store instrument details for future
        /// payments.
        ///
        /// Related guides: <a href="https://docs.stripe.com/payments/payment-methods">Payment
        /// Methods</a> and <a href="https://docs.stripe.com/payments/more-payment-scenarios">More
        /// Payment Scenarios</a>.
        /// </summary>
        [JsonProperty("payment_method")]
        [STJS.JsonPropertyName("payment_method")]
        public PaymentMethod PaymentMethod { get; set; }

        /// <summary>
        /// Represents a surcharge to be displayed on the reader.
        /// </summary>
        [JsonProperty("surcharge")]
        [STJS.JsonPropertyName("surcharge")]
        public ReaderActionCollectPaymentMethodSurcharge Surcharge { get; set; }
    }
}
