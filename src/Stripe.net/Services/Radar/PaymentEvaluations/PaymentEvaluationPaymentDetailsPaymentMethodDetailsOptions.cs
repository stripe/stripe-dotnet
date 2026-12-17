// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentEvaluationPaymentDetailsPaymentMethodDetailsOptions : INestedOptions
    {
        /// <summary>
        /// Billing information associated with the payment evaluation.
        /// </summary>
        [JsonProperty("billing_details")]
        [STJS.JsonPropertyName("billing_details")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsBillingDetailsOptions BillingDetails { get; set; }

        /// <summary>
        /// Masked/raw PAN card details to use as an alternative to a payment_method token.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsCardOptions Card { get; set; }

        /// <summary>
        /// Inline Cash App Pay details.
        /// </summary>
        [JsonProperty("cashapp")]
        [STJS.JsonPropertyName("cashapp")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsCashappOptions Cashapp { get; set; }

        /// <summary>
        /// ID of the payment method used in this payment evaluation.
        /// </summary>
        [JsonProperty("payment_method")]
        [STJS.JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Inline PayPal details.
        /// </summary>
        [JsonProperty("paypal")]
        [STJS.JsonPropertyName("paypal")]
        public PaymentEvaluationPaymentDetailsPaymentMethodDetailsPaypalOptions Paypal { get; set; }

        /// <summary>
        /// Type of the inline payment method details. Required when <c>payment_method</c> is
        /// omitted.
        /// One of: <c>card</c>, <c>cashapp</c>, or <c>paypal</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
