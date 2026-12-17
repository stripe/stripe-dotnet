// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationPaymentDetailsPaymentMethodDetails : StripeEntity<PaymentEvaluationPaymentDetailsPaymentMethodDetails>
    {
        /// <summary>
        /// Billing information associated with the payment evaluation.
        /// </summary>
        [JsonProperty("billing_details")]
        [STJS.JsonPropertyName("billing_details")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsBillingDetails BillingDetails { get; set; }

        /// <summary>
        /// Card details associated with the payment evaluation.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsCard Card { get; set; }

        /// <summary>
        /// Cash App Pay details associated with the payment evaluation.
        /// </summary>
        [JsonProperty("cashapp")]
        [STJS.JsonPropertyName("cashapp")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsCashapp Cashapp { get; set; }

        #region Expandable PaymentMethod

        /// <summary>
        /// (ID of the PaymentMethod)
        /// The payment method used in this payment evaluation.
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
        /// The payment method used in this payment evaluation.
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
        /// PayPal details associated with the payment evaluation.
        /// </summary>
        [JsonProperty("paypal")]
        [STJS.JsonPropertyName("paypal")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsPaypal Paypal { get; set; }

        /// <summary>
        /// Type of the inline payment method details.
        /// One of: <c>card</c>, <c>cashapp</c>, or <c>paypal</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
