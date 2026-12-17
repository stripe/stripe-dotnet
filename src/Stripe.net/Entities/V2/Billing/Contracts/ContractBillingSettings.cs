// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractBillingSettings : StripeEntity<ContractBillingSettings>
    {
        /// <summary>
        /// How Stripe collects payment. With <c>charge_automatically</c>, Stripe charges the
        /// customer's payment method. With <c>send_invoice</c>, Stripe emails the invoice and the
        /// customer pays it by the due date.
        /// One of: <c>charge_automatically</c>, or <c>send_invoice</c>.
        /// </summary>
        [JsonProperty("collection_method")]
        [STJS.JsonPropertyName("collection_method")]
        public string CollectionMethod { get; set; }

        /// <summary>
        /// The ID of the payment method that Stripe charges for the contract's invoices, for
        /// example <c>pm_123</c>. This is the contract's own payment method, or the customer's
        /// default payment method if the contract doesn't set one. Empty if neither is set.
        /// </summary>
        [JsonProperty("default_payment_method")]
        [STJS.JsonPropertyName("default_payment_method")]
        public string DefaultPaymentMethod { get; set; }

        /// <summary>
        /// How long the customer has to pay an invoice before it's past due. For example,
        /// <c>{interval: "day", interval_count: 30}</c> gives the customer 30 days. Applies when
        /// <c>collection_method</c> is <c>send_invoice</c>.
        /// </summary>
        [JsonProperty("invoice_time_until_due")]
        [STJS.JsonPropertyName("invoice_time_until_due")]
        public ContractBillingSettingsInvoiceTimeUntilDue InvoiceTimeUntilDue { get; set; }

        /// <summary>
        /// The ID of the payment method configuration that controls which payment methods the
        /// customer can use to pay invoices, for example <c>pmc_123</c>. This is the contract's own
        /// configuration, or the one that the contract inherits from the customer or your account.
        /// </summary>
        [JsonProperty("payment_method_configuration")]
        [STJS.JsonPropertyName("payment_method_configuration")]
        public string PaymentMethodConfiguration { get; set; }

        /// <summary>
        /// How Stripe calculates tax on the contract's invoices.
        /// </summary>
        [JsonProperty("tax")]
        [STJS.JsonPropertyName("tax")]
        public ContractBillingSettingsTax Tax { get; set; }
    }
}
