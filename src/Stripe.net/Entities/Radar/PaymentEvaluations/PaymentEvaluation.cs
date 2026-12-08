// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Payment Evaluations represent the risk lifecycle of an externally processed payment. It
    /// includes the Radar risk score from Stripe, payment outcome taken by the merchant or
    /// processor, and any post transaction events, such as refunds or disputes. See the <a
    /// href="https://stripe.com/radar/multiprocessor">Radar API guide</a> for integration
    /// steps.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluation : StripeEntity<PaymentEvaluation>, IHasId, IHasMetadata, IHasObject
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

        [JsonProperty("additional_details")]
        [STJS.JsonPropertyName("additional_details")]
        public PaymentEvaluationAdditionalDetails AdditionalDetails { get; set; }

        /// <summary>
        /// Client device metadata attached to this payment evaluation.
        /// </summary>
        [JsonProperty("client_device_metadata_details")]
        [STJS.JsonPropertyName("client_device_metadata_details")]
        public PaymentEvaluationClientDeviceMetadataDetails ClientDeviceMetadataDetails { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime CreatedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Customer details attached to this payment evaluation.
        /// </summary>
        [JsonProperty("customer_details")]
        [STJS.JsonPropertyName("customer_details")]
        public PaymentEvaluationCustomerDetails CustomerDetails { get; set; }

        /// <summary>
        /// Event information associated with the payment evaluation, such as refunds, dispute,
        /// early fraud warnings, or user interventions.
        /// </summary>
        [JsonProperty("events")]
        [STJS.JsonPropertyName("events")]
        public List<PaymentEvaluationEvent> Events { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Indicates the final outcome for the payment evaluation.
        /// </summary>
        [JsonProperty("outcome")]
        [STJS.JsonPropertyName("outcome")]
        public PaymentEvaluationOutcome Outcome { get; set; }

        /// <summary>
        /// Payment details attached to this payment evaluation.
        /// </summary>
        [JsonProperty("payment_details")]
        [STJS.JsonPropertyName("payment_details")]
        public PaymentEvaluationPaymentDetails PaymentDetails { get; set; }

        /// <summary>
        /// Recommended action for this payment based on its evaluated signals and rules.
        /// One of: <c>block</c>, <c>continue</c>, <c>continue_with_manual_review</c>,
        /// <c>request_three_d_secure</c>, or <c>reroute</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("recommended_action")]
        [STJS.JsonPropertyName("recommended_action")]
        public string RecommendedAction { get; set; }

        /// <summary>
        /// The signals requested for this payment evaluation. Only returned when creating a payment
        /// evaluation. Includes the default signal list when <c>requested_signals</c> is omitted
        /// from the request.
        /// One of: <c>bank_initiated_return</c>, <c>bot</c>, <c>card_testing</c>,
        /// <c>early_fraud_warning</c>, <c>fraudulent_dispute</c>, or <c>fraudulent_payment</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("requested_signals")]
        [STJS.JsonPropertyName("requested_signals")]
        public List<string> RequestedSignals { get; set; }

        /// <summary>
        /// Details about Radar Rules associated with the payment evaluation.
        /// </summary>
        [JsonProperty("rules")]
        [STJS.JsonPropertyName("rules")]
        public PaymentEvaluationRules Rules { get; set; }

        /// <summary>
        /// Collection of signals for this payment evaluation.
        /// </summary>
        [JsonProperty("signals")]
        [STJS.JsonPropertyName("signals")]
        public PaymentEvaluationSignals Signals { get; set; }
    }
}
