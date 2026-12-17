// File generated from our OpenAPI spec
namespace Stripe.V2.Payments
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OffSessionPaymentCreateOptions : BaseOptions, IHasMetadata
    {
        /// <summary>
        /// Provides industry-specific information about the amount.
        /// </summary>
        [JsonProperty("amount_details")]
        [STJS.JsonPropertyName("amount_details")]
        public OffSessionPaymentCreateAmountDetailsOptions AmountDetails { get; set; }

        /// <summary>
        /// The amount of the application fee (if any) that will be requested to be applied to the
        /// payment and transferred to the application owner's Stripe account.
        /// </summary>
        [JsonProperty("application_fee_amount")]
        [STJS.JsonPropertyName("application_fee_amount")]
        public V2.Amount ApplicationFeeAmount { get; set; }

        /// <summary>
        /// Settings for automatic tax calculation. You can only use this parameter with
        /// <c>items</c>.
        /// </summary>
        [JsonProperty("automatic_tax")]
        [STJS.JsonPropertyName("automatic_tax")]
        public OffSessionPaymentCreateAutomaticTaxOptions AutomaticTax { get; set; }

        /// <summary>
        /// Three-letter ISO currency code, in lowercase.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// ID of the Customer to which this OffSessionPayment belongs. Provide exactly one of
        /// customer or customer_account.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// ID of the Account representing the customer to which this OffSessionPayment belongs.
        /// Provide exactly one of customer or customer_account. Payment methods attached to other
        /// Accounts cannot be used with this OffSessionPayment.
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
        /// ID of the FuturePaymentContext associated with this OffSessionPayment. Provide
        /// <c>items</c> when you set this parameter.
        /// </summary>
        [JsonProperty("future_payment_context")]
        [STJS.JsonPropertyName("future_payment_context")]
        public string FuturePaymentContext { get; set; }

        /// <summary>
        /// Additional fields to include in the response.
        /// </summary>
        [JsonProperty("include")]
        [STJS.JsonPropertyName("include")]
        public List<string> Include { get; set; }

        /// <summary>
        /// A list of items the customer will purchase. Provide exactly one of <c>raw_amount</c> or
        /// <c>items</c>.
        /// </summary>
        [JsonProperty("items")]
        [STJS.JsonPropertyName("items")]
        public List<OffSessionPaymentCreateItemOptions> Items { get; set; }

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
        public OffSessionPaymentCreatePaymentDetailsOptions PaymentDetails { get; set; }

        /// <summary>
        /// ID of the payment method used in this OffSessionPayment.
        /// </summary>
        [JsonProperty("payment_method")]
        [STJS.JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// If provided, this hash will be used to create a PaymentMethod. The new PaymentMethod
        /// will appear in the payment_method property on the OffSessionPayment.
        /// </summary>
        [JsonProperty("payment_method_data")]
        [STJS.JsonPropertyName("payment_method_data")]
        public OffSessionPaymentCreatePaymentMethodDataOptions PaymentMethodData { get; set; }

        /// <summary>
        /// Payment method options for the off-session payment.
        /// </summary>
        [JsonProperty("payment_method_options")]
        [STJS.JsonPropertyName("payment_method_options")]
        public OffSessionPaymentCreatePaymentMethodOptionsOptions PaymentMethodOptions { get; set; }

        /// <summary>
        /// Details about the payments orchestration configuration.
        /// </summary>
        [JsonProperty("payments_orchestration")]
        [STJS.JsonPropertyName("payments_orchestration")]
        public OffSessionPaymentCreatePaymentsOrchestrationOptions PaymentsOrchestration { get; set; }

        /// <summary>
        /// The amount to collect without itemization. Provide exactly one of <c>raw_amount</c> or
        /// <c>items</c>.
        /// </summary>
        [JsonProperty("raw_amount")]
        [STJS.JsonPropertyName("raw_amount")]
        public OffSessionPaymentCreateRawAmountOptions RawAmount { get; set; }

        /// <summary>
        /// Retry configuration for this OffSessionPayment.
        /// </summary>
        [JsonProperty("retries")]
        [STJS.JsonPropertyName("retries")]
        public OffSessionPaymentCreateRetriesOptions Retries { get; set; }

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
        /// The data that automatically creates a Transfer after the payment finalizes. Learn more
        /// about the use case for <a
        /// href="https://docs.stripe.com/payments/connected-accounts">connected accounts</a>.
        /// </summary>
        [JsonProperty("transfer_data")]
        [STJS.JsonPropertyName("transfer_data")]
        public OffSessionPaymentCreateTransferDataOptions TransferData { get; set; }
    }
}
