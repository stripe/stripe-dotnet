// File generated from our OpenAPI spec
namespace Stripe.BillingPortal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ConfigurationFeaturesOptions : INestedOptions
    {
        /// <summary>
        /// Information about binding new portal sessions to their first browser.
        /// </summary>
        [JsonProperty("browser_binding")]
        [STJS.JsonPropertyName("browser_binding")]
        public ConfigurationFeaturesBrowserBindingOptions BrowserBinding { get; set; }

        /// <summary>
        /// Information about updating the customer details in the portal.
        /// </summary>
        [JsonProperty("customer_update")]
        [STJS.JsonPropertyName("customer_update")]
        public ConfigurationFeaturesCustomerUpdateOptions CustomerUpdate { get; set; }

        /// <summary>
        /// Information about showing the billing history in the portal.
        /// </summary>
        [JsonProperty("invoice_history")]
        [STJS.JsonPropertyName("invoice_history")]
        public ConfigurationFeaturesInvoiceHistoryOptions InvoiceHistory { get; set; }

        /// <summary>
        /// Information about updating payment methods in the portal.
        /// </summary>
        [JsonProperty("payment_method_update")]
        [STJS.JsonPropertyName("payment_method_update")]
        public ConfigurationFeaturesPaymentMethodUpdateOptions PaymentMethodUpdate { get; set; }

        /// <summary>
        /// Information about canceling subscriptions in the portal.
        /// </summary>
        [JsonProperty("subscription_cancel")]
        [STJS.JsonPropertyName("subscription_cancel")]
        public ConfigurationFeaturesSubscriptionCancelOptions SubscriptionCancel { get; set; }

        /// <summary>
        /// Information about pausing subscriptions in the portal.
        /// </summary>
        [JsonProperty("subscription_pause")]
        [STJS.JsonPropertyName("subscription_pause")]
        public ConfigurationFeaturesSubscriptionPauseOptions SubscriptionPause { get; set; }

        /// <summary>
        /// Information about updating subscriptions in the portal.
        /// </summary>
        [JsonProperty("subscription_update")]
        [STJS.JsonPropertyName("subscription_update")]
        public ConfigurationFeaturesSubscriptionUpdateOptions SubscriptionUpdate { get; set; }
    }
}
