// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItemsColumn : StripeEntity<InvoiceRenderingTemplateRenderingSettingsLineItemsColumn>
    {
        [JsonProperty("custom_plain_text_cel")]
        [STJS.JsonPropertyName("custom_plain_text_cel")]
        public InvoiceRenderingTemplateRenderingSettingsLineItemsColumnCustomPlainTextCel CustomPlainTextCel { get; set; }

        /// <summary>
        /// The stable key of this column within the template.
        /// </summary>
        [JsonProperty("key")]
        [STJS.JsonPropertyName("key")]
        public string Key { get; set; }

        /// <summary>
        /// The merchant's column heading. Null uses the standard heading in the invoice's language.
        /// </summary>
        [JsonProperty("label")]
        [STJS.JsonPropertyName("label")]
        public string Label { get; set; }

        /// <summary>
        /// The type of column.
        /// One of: <c>amount</c>, <c>custom_plain_text_cel</c>, <c>description</c>,
        /// <c>quantity</c>, <c>tax</c>, or <c>unit_price</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// The column visibility mode. Tax defaults to auto, following invoice tax-display rules.
        /// Merchants can override it with visible or hidden; other columns use visible or hidden.
        /// One of: <c>auto</c>, <c>hidden</c>, or <c>visible</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("visibility")]
        [STJS.JsonPropertyName("visibility")]
        public string Visibility { get; set; }
    }
}
