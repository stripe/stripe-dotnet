// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// An OffSessionPayment allows you to create your own payment flow for recurring and
    /// unscheduled payments. In a single API request, you can initiate a payment and leverage
    /// Stripe's AI-powered <a
    /// href="https://docs.stripe.com/payments/off-session-payments/smart-retries">Smart
    /// Retries</a> to choose the best times to retry failures to increase the chance of a
    /// successful payment. To properly interface with OffSessionPayments, we recommend setting
    /// up an event destination to listen to webhook notifications, as the OffSessionPayment
    /// will transition through its lifecycle asynchronously. Related guide: <a
    /// href="https://docs.stripe.com/payments/off-session-payments">Off-Session Payments
    /// API</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class OffSessionPayment : StripeEntity<OffSessionPayment>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Provides industry-specific information about the amount.
        /// </summary>
        [JsonProperty("amount_details")]
        [STJS.JsonPropertyName("amount_details")]
        public OffSessionPaymentAmountDetails AmountDetails { get; set; }

        /// <summary>
        /// The total amount to collect, including tax when applicable.
        /// </summary>
        [JsonProperty("amount_total")]
        [STJS.JsonPropertyName("amount_total")]
        public V2.Amount AmountTotal { get; set; }

        /// <summary>
        /// The application associated with this OffSessionPayment.
        /// </summary>
        [JsonProperty("application")]
        [STJS.JsonPropertyName("application")]
        public string Application { get; set; }

        /// <summary>
        /// The amount of the application fee requested to be applied to the payment.
        /// </summary>
        [JsonProperty("application_fee_amount_requested")]
        [STJS.JsonPropertyName("application_fee_amount_requested")]
        public V2.Amount ApplicationFeeAmountRequested { get; set; }

        /// <summary>
        /// Details about automatic tax calculation.
        /// </summary>
        [JsonProperty("automatic_tax")]
        [STJS.JsonPropertyName("automatic_tax")]
        public OffSessionPaymentAutomaticTax AutomaticTax { get; set; }

        /// <summary>
        /// Creation time of the OffSessionPayment. Represented as a RFC 3339 date &amp; time UTC
        /// value in millisecond precision, for example: 2022-09-18T13:22:18.123Z.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Three-letter ISO currency code, in lowercase.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// ID of the Customer to which this OffSessionPayment belongs, if one exists.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// ID of the Account representing the customer to which this OffSessionPayment belongs, if
        /// one exists.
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
        /// The reason why the OffSessionPayment failed.
        /// One of: <c>customer_invalid</c>, <c>exceeded_retry_window</c>,
        /// <c>no_valid_payment_method</c>, <c>payment_method_currency_invalid</c>,
        /// <c>rejected_by_partner</c>, or <c>retries_exhausted</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("failure_reason")]
        [STJS.JsonPropertyName("failure_reason")]
        public string FailureReason { get; set; }

        /// <summary>
        /// ID of the FuturePaymentContext associated with this OffSessionPayment, if one exists.
        /// </summary>
        [JsonProperty("future_payment_context")]
        [STJS.JsonPropertyName("future_payment_context")]
        public string FuturePaymentContext { get; set; }

        /// <summary>
        /// The persisted item groups for this OffSessionPayment, in their original order. Null for
        /// raw-amount payments.
        /// </summary>
        [JsonProperty("items")]
        [STJS.JsonPropertyName("items")]
        public List<OffSessionPaymentItem> Items { get; set; }

        /// <summary>
        /// Payment attempt record for the latest attempt, if one exists.
        /// </summary>
        [JsonProperty("latest_payment_attempt_record")]
        [STJS.JsonPropertyName("latest_payment_attempt_record")]
        public string LatestPaymentAttemptRecord { get; set; }

        /// <summary>
        /// Details from the latest Payment Attempt Record, if one exists.
        /// </summary>
        [JsonProperty("latest_payment_attempt_record_details")]
        [STJS.JsonPropertyName("latest_payment_attempt_record_details")]
        public OffSessionPaymentLatestPaymentAttemptRecordDetails LatestPaymentAttemptRecordDetails { get; set; }

        /// <summary>
        /// Has the value true if the object exists in live mode or the value false if the object
        /// exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format. Learn more about <a
        /// href="https://docs.stripe.com/payments/payment-intents#storing-information-in-metadata">storing
        /// information in metadata</a>.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The account (if any) for which the funds of the OffSessionPayment are intended.
        /// </summary>
        [JsonProperty("on_behalf_of")]
        [STJS.JsonPropertyName("on_behalf_of")]
        public string OnBehalfOf { get; set; }

        /// <summary>
        /// Provides industry-specific information about the payment.
        /// </summary>
        [JsonProperty("payment_details")]
        [STJS.JsonPropertyName("payment_details")]
        public OffSessionPaymentPaymentDetails PaymentDetails { get; set; }

        /// <summary>
        /// ID of the payment method used in this OffSessionPayment.
        /// </summary>
        [JsonProperty("payment_method")]
        [STJS.JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Payment record associated with the OffSessionPayment.
        /// </summary>
        [JsonProperty("payment_record")]
        [STJS.JsonPropertyName("payment_record")]
        public string PaymentRecord { get; set; }

        /// <summary>
        /// Details about the payments orchestration configuration.
        /// </summary>
        [JsonProperty("payments_orchestration")]
        [STJS.JsonPropertyName("payments_orchestration")]
        public OffSessionPaymentPaymentsOrchestration PaymentsOrchestration { get; set; }

        /// <summary>
        /// Presentment currency configured on the associated FuturePaymentContext, available
        /// regardless of payment progress. Null when the context has no Adaptive Pricing
        /// configuration.
        /// </summary>
        [JsonProperty("presentment_details")]
        [STJS.JsonPropertyName("presentment_details")]
        public OffSessionPaymentPresentmentDetails PresentmentDetails { get; set; }

        /// <summary>
        /// Retry configuration and attempts for this OffSessionPayment.
        /// </summary>
        [JsonProperty("retries")]
        [STJS.JsonPropertyName("retries")]
        public OffSessionPaymentRetries Retries { get; set; }

        /// <summary>
        /// Text that appears on the customer's statement as the statement descriptor for a non-card
        /// charge. This value overrides the account's default statement descriptor. For information
        /// about requirements, including the 22-character limit, see the <a
        /// href="https://docs.stripe.com/get-started/account/statement-descriptors">Statement
        /// Descriptor docs</a>.
        /// </summary>
        [JsonProperty("statement_descriptor")]
        [STJS.JsonPropertyName("statement_descriptor")]
        public string StatementDescriptor { get; set; }

        /// <summary>
        /// Provides information about a card charge. Concatenated to the account's <a
        /// href="https://docs.stripe.com/get-started/account/statement-descriptors#static">statement
        /// descriptor prefix</a> to form the complete statement descriptor that appears on the
        /// customer's statement.
        /// </summary>
        [JsonProperty("statement_descriptor_suffix")]
        [STJS.JsonPropertyName("statement_descriptor_suffix")]
        public string StatementDescriptorSuffix { get; set; }

        /// <summary>
        /// Status of this OffSessionPayment, one of <c>pending_initial_attempt</c>,
        /// <c>pending_retry</c>, <c>processing</c>, <c>failed</c>, <c>canceled</c>,
        /// <c>succeeded</c>, or <c>paused</c>.
        /// One of: <c>canceled</c>, <c>failed</c>, <c>paused</c>, <c>pending_initial_attempt</c>,
        /// <c>pending_retry</c>, <c>processing</c>, or <c>succeeded</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Provides a way to schedule deferred payments for cards and debits, in YYYY-MM-DD format.
        /// </summary>
        [JsonProperty("target_date")]
        [STJS.JsonPropertyName("target_date")]
        public string TargetDate { get; set; }

        /// <summary>
        /// Test clock that can be used to advance the retry attempts in a sandbox.
        /// </summary>
        [JsonProperty("test_clock")]
        [STJS.JsonPropertyName("test_clock")]
        public string TestClock { get; set; }

        /// <summary>
        /// Subtotal and tax for an itemized OffSessionPayment. Null for raw-amount payments.
        /// </summary>
        [JsonProperty("total_details")]
        [STJS.JsonPropertyName("total_details")]
        public OffSessionPaymentTotalDetails TotalDetails { get; set; }

        /// <summary>
        /// The data that automatically creates a Transfer after the payment finalizes. Learn more
        /// about the use case for <a
        /// href="https://docs.stripe.com/payments/connected-accounts">connected accounts</a>.
        /// </summary>
        [JsonProperty("transfer_data")]
        [STJS.JsonPropertyName("transfer_data")]
        public OffSessionPaymentTransferData TransferData { get; set; }
    }
}
