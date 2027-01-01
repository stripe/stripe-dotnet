// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsInvoicePdfBlockCustomHtmlCelOptions : INestedOptions
    {
        /// <summary>
        /// A CEL expression that returns an HTML string, at most 5,000 characters. Required when
        /// <c>type</c> is <c>code_snippet</c>; rejected otherwise.
        /// </summary>
        [JsonProperty("code_snippet")]
        [STJS.JsonPropertyName("code_snippet")]
        public string CodeSnippet { get; set; }

        /// <summary>
        /// ID of a File containing one CEL expression that returns an HTML string, as UTF-8 text.
        /// Required when <c>type</c> is <c>file</c>; rejected otherwise.
        /// </summary>
        [JsonProperty("file")]
        [STJS.JsonPropertyName("file")]
        public string File { get; set; }

        /// <summary>
        /// How the CEL expression is supplied.
        /// One of: <c>code_snippet</c>, or <c>file</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
