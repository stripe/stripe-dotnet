// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationSignals : StripeEntity<PaymentEvaluationSignals>
    {
        /// <summary>
        /// A payment evaluation signal with evaluated_at, risk_level, and score fields.
        /// </summary>
        [JsonProperty("bank_initiated_return")]
        [STJS.JsonPropertyName("bank_initiated_return")]
        public PaymentEvaluationSignalsBankInitiatedReturn BankInitiatedReturn { get; set; }

        /// <summary>
        /// The likelihood that a bot, agent, or automated process is responsible for this
        /// <c>PaymentEvaluation</c>.
        /// </summary>
        [JsonProperty("bot")]
        [STJS.JsonPropertyName("bot")]
        public PaymentEvaluationSignalsBot Bot { get; set; }

        /// <summary>
        /// The likelihood that this <c>PaymentEvaluation</c> is part of a card testing attack.
        /// </summary>
        [JsonProperty("card_testing")]
        [STJS.JsonPropertyName("card_testing")]
        public PaymentEvaluationSignalsCardTesting CardTesting { get; set; }

        /// <summary>
        /// The likelihood that this <c>PaymentEvaluation</c> results in an early fraud warning.
        /// </summary>
        [JsonProperty("early_fraud_warning")]
        [STJS.JsonPropertyName("early_fraud_warning")]
        public PaymentEvaluationSignalsEarlyFraudWarning EarlyFraudWarning { get; set; }

        /// <summary>
        /// The likelihood that this <c>PaymentEvaluation</c> results in a dispute with reason code
        /// <c>fraudulent</c>.
        /// </summary>
        [JsonProperty("fraudulent_dispute")]
        [STJS.JsonPropertyName("fraudulent_dispute")]
        public PaymentEvaluationSignalsFraudulentDispute FraudulentDispute { get; set; }

        /// <summary>
        /// A payment evaluation signal with evaluated_at, risk_level, and score fields.
        /// </summary>
        [JsonProperty("fraudulent_payment")]
        [STJS.JsonPropertyName("fraudulent_payment")]
        public PaymentEvaluationSignalsFraudulentPayment FraudulentPayment { get; set; }
    }
}
