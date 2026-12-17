// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateBillingSettingsOptions : INestedOptions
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
        /// The ID of the payment method to charge for the contract's invoices, for example
        /// <c>pm_123</c>. To fall back to the customer's default payment method, set this to
        /// <c>null</c> or an empty string. Omitted values stay unchanged.
        /// </summary>
        [JsonProperty("default_payment_method")]
        [STJS.JsonPropertyName("default_payment_method")]
        public string DefaultPaymentMethod { get; set; }

        /// <summary>
        /// How long the customer has to pay an invoice before it's past due. For example,
        /// <c>{interval: "day", interval_count: 30}</c> gives the customer 30 days. You can set
        /// this only when <c>collection_method</c> is <c>send_invoice</c>.
        /// </summary>
        [JsonProperty("invoice_time_until_due")]
        [STJS.JsonPropertyName("invoice_time_until_due")]
        public ContractUpdateBillingSettingsInvoiceTimeUntilDueOptions InvoiceTimeUntilDue { get; set; }

        /// <summary>
        /// The ID of a payment method configuration, for example <c>pmc_123</c>. It controls which
        /// payment methods the customer can use to pay invoices. To fall back to the customer's
        /// setting or your account's default, set this to <c>null</c> or an empty string.
        /// </summary>
        [JsonProperty("payment_method_configuration")]
        [STJS.JsonPropertyName("payment_method_configuration")]
        public string PaymentMethodConfiguration { get; set; }

        /// <summary>
        /// How Stripe calculates tax on the contract's invoices. For example, use <c>{type:
        /// "automatic"}</c> to let Stripe Tax calculate tax.
        /// </summary>
        [JsonProperty("tax")]
        [STJS.JsonPropertyName("tax")]
        public ContractUpdateBillingSettingsTaxOptions Tax { get; set; }
    }
}
