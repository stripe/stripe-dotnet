// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItemsColumnCustomPlainTextCelOptions : INestedOptions
    {
        /// <summary>
        /// A CEL expression that takes an invoice line item and returns a string. Maximum 1,024
        /// characters. Required for a new custom column; omission preserves an existing column's
        /// expression.
        /// </summary>
        [JsonProperty("cel_expression")]
        [STJS.JsonPropertyName("cel_expression")]
        public string CelExpression { get; set; }
    }
}
