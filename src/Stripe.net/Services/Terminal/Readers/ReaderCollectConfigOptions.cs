// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ReaderCollectConfigOptions : INestedOptions
    {
        /// <summary>
        /// This field indicates whether this payment method can be shown again to its customer in a
        /// checkout flow. Stripe products such as Checkout and Elements use this field to determine
        /// whether a payment method can be shown as a saved payment method in a checkout flow.
        /// One of: <c>always</c>, <c>limited</c>, or <c>unspecified</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("allow_redisplay")]
        [STJS.JsonPropertyName("allow_redisplay")]
        public string AllowRedisplay { get; set; }

        /// <summary>
        /// Enables cancel button on transaction screens.
        /// </summary>
        [JsonProperty("enable_customer_cancellation")]
        [STJS.JsonPropertyName("enable_customer_cancellation")]
        public bool? EnableCustomerCancellation { get; set; }

        /// <summary>
        /// The gift card brand to use in the transaction.
        /// One of: <c>fiserv_valuelink</c>, or <c>svs</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("gift_card_brand")]
        [STJS.JsonPropertyName("gift_card_brand")]
        public string GiftCardBrand { get; set; }

        /// <summary>
        /// Override showing a tipping selection screen on this transaction.
        /// </summary>
        [JsonProperty("skip_tipping")]
        [STJS.JsonPropertyName("skip_tipping")]
        public bool? SkipTipping { get; set; }

        /// <summary>
        /// Surcharge notice that will be displayed to the customer on the reader screen.
        /// </summary>
        [JsonProperty("surcharge_notice")]
        [STJS.JsonPropertyName("surcharge_notice")]
        public string SurchargeNotice { get; set; }

        /// <summary>
        /// Tipping configuration for this transaction.
        /// </summary>
        [JsonProperty("tipping")]
        [STJS.JsonPropertyName("tipping")]
        public ReaderCollectConfigTippingOptions Tipping { get; set; }
    }
}
