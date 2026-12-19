// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomHtmlCel : StripeEntity<InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomHtmlCel>
    {
        /// <summary>
        /// The inline CEL expression for this block. Present only when <c>type</c> is
        /// <c>code_snippet</c>.
        /// </summary>
        [JsonProperty("code_snippet")]
        [STJS.JsonPropertyName("code_snippet")]
        public string CodeSnippet { get; set; }

        /// <summary>
        /// ID of the File that contains the CEL expression for this block. Present only when
        /// <c>type</c> is <c>file</c>.
        /// </summary>
        [JsonProperty("file")]
        [STJS.JsonPropertyName("file")]
        public string File { get; set; }

        /// <summary>
        /// Where the CEL expression for this block comes from.
        /// One of: <c>code_snippet</c>, or <c>file</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
