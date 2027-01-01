// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockOptions : INestedOptions
    {
        /// <summary>
        /// Configuration for a repeatable block whose HTML comes from a CEL expression. Omit this
        /// hash on a keyed update to retain the saved expression; supply it to replace the
        /// expression.
        /// </summary>
        [JsonProperty("custom_html_cel")]
        [STJS.JsonPropertyName("custom_html_cel")]
        public InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomHtmlCelOptions CustomHtmlCel { get; set; }

        /// <summary>
        /// Configuration for a repeatable literal text block. Omit this hash on a keyed update to
        /// retain saved text; supply it to replace the text.
        /// </summary>
        [JsonProperty("custom_plain_text")]
        [STJS.JsonPropertyName("custom_plain_text")]
        public InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomPlainTextOptions CustomPlainText { get; set; }

        /// <summary>
        /// Configuration for a custom CEL text block.
        /// </summary>
        [JsonProperty("custom_plain_text_cel")]
        [STJS.JsonPropertyName("custom_plain_text_cel")]
        public InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomPlainTextCelOptions CustomPlainTextCel { get; set; }

        /// <summary>
        /// A unique key within this template's blocks. Generated when omitted.
        /// </summary>
        [JsonProperty("key")]
        [STJS.JsonPropertyName("key")]
        public string Key { get; set; }

        /// <summary>
        /// The type of content block. Required when updating a block without a key matching an
        /// existing block in the current template version. For a matching key, omit type to retain
        /// the existing type; if supplied, it must match.
        /// One of: <c>custom_html_cel</c>, <c>custom_plain_text</c>, <c>custom_plain_text_cel</c>,
        /// <c>footer_content</c>, <c>invoice_details</c>, <c>line_items</c>, <c>parties</c>,
        /// <c>payment_remittance_instructions</c>, <c>qr_code</c>, <c>status_and_memo</c>,
        /// <c>tax_footnotes</c>, or <c>title_and_logo</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
