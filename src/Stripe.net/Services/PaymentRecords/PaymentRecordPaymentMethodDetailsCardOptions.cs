// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class PaymentRecordPaymentMethodDetailsCardOptions : INestedOptions
    {
        /// <summary>
        /// Verification checks performed on the card.
        /// </summary>
        [JsonProperty("checks")]
        [STJS.JsonPropertyName("checks")]
        public PaymentRecordPaymentMethodDetailsCardChecksOptions Checks { get; set; }

        /// <summary>
        /// The merchant category code (MCC) for this payment attempt, as a four-digit string. For
        /// example, <c>5812</c>.
        /// </summary>
        [JsonProperty("mcc")]
        [STJS.JsonPropertyName("mcc")]
        public string Mcc { get; set; }

        /// <summary>
        /// Identifies which network this charge was processed on. Can be <c>amex</c>,
        /// <c>cartes_bancaires</c>, <c>diners</c>, <c>discover</c>, <c>eftpos_au</c>,
        /// <c>interac</c>, <c>jcb</c>, <c>link</c>, <c>mastercard</c>, <c>unionpay</c>,
        /// <c>visa</c>, or <c>unknown</c>.
        /// One of: <c>amex</c>, <c>cartes_bancaires</c>, <c>diners</c>, <c>discover</c>,
        /// <c>eftpos_au</c>, <c>interac</c>, <c>jcb</c>, <c>link</c>, <c>mastercard</c>,
        /// <c>unionpay</c>, <c>unknown</c>, or <c>visa</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("network")]
        [STJS.JsonPropertyName("network")]
        public string Network { get; set; }

        /// <summary>
        /// Advice code from the card network for the failed payment.
        /// </summary>
        [JsonProperty("network_advice_code")]
        [STJS.JsonPropertyName("network_advice_code")]
        public string NetworkAdviceCode { get; set; }

        /// <summary>
        /// Decline code from the card network for the failed payment.
        /// </summary>
        [JsonProperty("network_decline_code")]
        [STJS.JsonPropertyName("network_decline_code")]
        public string NetworkDeclineCode { get; set; }

        /// <summary>
        /// Populated if this transaction used 3D Secure authentication.
        /// </summary>
        [JsonProperty("three_d_secure")]
        [STJS.JsonPropertyName("three_d_secure")]
        public PaymentRecordPaymentMethodDetailsCardThreeDSecureOptions ThreeDSecure { get; set; }
    }
}
