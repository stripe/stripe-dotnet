// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ReaderActionCollectPaymentMethodCollectConfig : StripeEntity<ReaderActionCollectPaymentMethodCollectConfig>
    {
        /// <summary>
        /// Enable customer-initiated cancellation when processing this payment.
        /// </summary>
        [JsonProperty("enable_customer_cancellation")]
        [STJS.JsonPropertyName("enable_customer_cancellation")]
        public bool EnableCustomerCancellation { get; set; }

        /// <summary>
        /// Override showing a tipping selection screen on this transaction.
        /// </summary>
        [JsonProperty("skip_tipping")]
        [STJS.JsonPropertyName("skip_tipping")]
        public bool SkipTipping { get; set; }

        /// <summary>
        /// Surcharge notice to be displayed to the cardholder on the reader screen.
        /// </summary>
        [JsonProperty("surcharge_notice")]
        [STJS.JsonPropertyName("surcharge_notice")]
        public string SurchargeNotice { get; set; }

        /// <summary>
        /// Represents a per-transaction tipping configuration.
        /// </summary>
        [JsonProperty("tipping")]
        [STJS.JsonPropertyName("tipping")]
        public ReaderActionCollectPaymentMethodCollectConfigTipping Tipping { get; set; }
    }
}
