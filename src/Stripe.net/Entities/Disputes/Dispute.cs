// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A dispute occurs when a customer questions your charge with their card issuer. When this
    /// happens, you have the opportunity to respond to the dispute with evidence that shows
    /// that the charge is legitimate.
    ///
    /// Related guide: <a href="https://docs.stripe.com/disputes">Disputes and fraud</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Dispute : StripeEntity<Dispute>, IHasId, IHasMetadata, IHasObject, IBalanceTransactionSource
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
        /// Disputed amount. Usually the amount of the charge, but it can differ (usually because of
        /// currency fluctuation or because only part of the order is disputed).
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// The amount you want to contest, in the dispute's currency. Setting this to less than the
        /// full dispute amount means accepting the loss on the remaining amount. If not specified,
        /// the entire disputed amount is contested.
        /// </summary>
        [JsonProperty("amount_to_counter")]
        [STJS.JsonPropertyName("amount_to_counter")]
        public long AmountToCounter { get; set; }

        /// <summary>
        /// List of balance transactions that show funds withdrawn and reinstated to your Stripe
        /// account as a result of this dispute.
        /// </summary>
        [JsonProperty("balance_transactions")]
        [STJS.JsonPropertyName("balance_transactions")]
        public List<BalanceTransaction> BalanceTransactions { get; set; }

        #region Expandable Charge

        /// <summary>
        /// (ID of the Charge)
        /// ID of the charge that's disputed.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string ChargeId
        {
            get => this.InternalCharge?.Id;
            set => this.InternalCharge = SetExpandableFieldId(value, this.InternalCharge);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the charge that's disputed.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Charge Charge
        {
            get => this.InternalCharge?.ExpandedObject;
            set => this.InternalCharge = SetExpandableFieldObject(value, this.InternalCharge);
        }

        [JsonProperty("charge")]
        [JsonConverter(typeof(ExpandableFieldConverter<Charge>))]
        [STJS.JsonPropertyName("charge")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Charge>))]
        internal ExpandableField<Charge> InternalCharge { get; set; }
        #endregion

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// List of eligibility types that are included in <c>enhanced_evidence</c>.
        /// One of: <c>mastercard_compliance</c>, <c>visa_compelling_evidence_3</c>, or
        /// <c>visa_compliance</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("enhanced_eligibility_types")]
        [STJS.JsonPropertyName("enhanced_eligibility_types")]
        public List<string> EnhancedEligibilityTypes { get; set; }

        [JsonProperty("evidence")]
        [STJS.JsonPropertyName("evidence")]
        public DisputeEvidence Evidence { get; set; }

        [JsonProperty("evidence_details")]
        [STJS.JsonPropertyName("evidence_details")]
        public DisputeEvidenceDetails EvidenceDetails { get; set; }

        /// <summary>
        /// Intended submission method for the dispute.
        /// One of: <c>manual</c>, <c>prefer_manual</c>, <c>prefer_smart_disputes</c>, or
        /// <c>smart_disputes</c>.
        /// </summary>
        [JsonProperty("intended_submission_method")]
        [STJS.JsonPropertyName("intended_submission_method")]
        public string IntendedSubmissionMethod { get; set; }

        /// <summary>
        /// If true, it's still possible to refund the disputed payment. After the payment has been
        /// fully refunded, no further funds are withdrawn from your Stripe account as a result of
        /// this dispute.
        /// </summary>
        [JsonProperty("is_charge_refundable")]
        [STJS.JsonPropertyName("is_charge_refundable")]
        public bool IsChargeRefundable { get; set; }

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
        /// Network-dependent reason code for the dispute.
        /// </summary>
        [JsonProperty("network_reason_code")]
        [STJS.JsonPropertyName("network_reason_code")]
        public string NetworkReasonCode { get; set; }

        #region Expandable PaymentIntent

        /// <summary>
        /// (ID of the PaymentIntent)
        /// ID of the PaymentIntent that's disputed.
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
        /// ID of the PaymentIntent that's disputed.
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

        [JsonProperty("payment_method_details")]
        [STJS.JsonPropertyName("payment_method_details")]
        public DisputePaymentMethodDetails PaymentMethodDetails { get; set; }

        #region Expandable PaymentRecord

        /// <summary>
        /// (ID of the PaymentRecord)
        /// The PaymentRecord corresponding to the charge that is disputed. This field is populated
        /// only for payments with a corresponding PaymentRecord. Otherwise, it is null.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PaymentRecordId
        {
            get => this.InternalPaymentRecord?.Id;
            set => this.InternalPaymentRecord = SetExpandableFieldId(value, this.InternalPaymentRecord);
        }

        /// <summary>
        /// (Expanded)
        /// The PaymentRecord corresponding to the charge that is disputed. This field is populated
        /// only for payments with a corresponding PaymentRecord. Otherwise, it is null.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PaymentRecord PaymentRecord
        {
            get => this.InternalPaymentRecord?.ExpandedObject;
            set => this.InternalPaymentRecord = SetExpandableFieldObject(value, this.InternalPaymentRecord);
        }

        [JsonProperty("payment_record")]
        [JsonConverter(typeof(ExpandableFieldConverter<PaymentRecord>))]
        [STJS.JsonPropertyName("payment_record")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PaymentRecord>))]
        internal ExpandableField<PaymentRecord> InternalPaymentRecord { get; set; }
        #endregion

        /// <summary>
        /// Reason given by cardholder for dispute. Possible values are <c>bank_cannot_process</c>,
        /// <c>check_returned</c>, <c>credit_not_processed</c>, <c>customer_initiated</c>,
        /// <c>debit_not_authorized</c>, <c>duplicate</c>, <c>fraudulent</c>, <c>general</c>,
        /// <c>incorrect_account_details</c>, <c>insufficient_funds</c>, <c>noncompliant</c>,
        /// <c>product_not_received</c>, <c>product_unacceptable</c>, <c>subscription_canceled</c>,
        /// or <c>unrecognized</c>. Learn more about <a
        /// href="https://docs.stripe.com/disputes/categories">dispute reasons</a>.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonProperty("smart_disputes")]
        [STJS.JsonPropertyName("smart_disputes")]
        public DisputeSmartDisputes SmartDisputes { get; set; }

        /// <summary>
        /// The current status of a dispute. Possible values include:<c>warning_needs_response</c>,
        /// <c>warning_under_review</c>, <c>warning_closed</c>, <c>needs_response</c>,
        /// <c>under_review</c>, <c>appeal_needs_response</c>, <c>appeal_under_review</c>,
        /// <c>won</c>, <c>lost</c>, or <c>prevented</c>.
        /// One of: <c>appeal_needs_response</c>, <c>appeal_under_review</c>, <c>lost</c>,
        /// <c>needs_response</c>, <c>prevented</c>, <c>under_review</c>, <c>warning_closed</c>,
        /// <c>warning_needs_response</c>, <c>warning_under_review</c>, or <c>won</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
