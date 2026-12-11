// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItemsColumnCustomPlainTextCel : StripeEntity<InvoiceRenderingTemplateRenderingSettingsLineItemsColumnCustomPlainTextCel>
    {
        /// <summary>
        /// The merchant's CEL expression for this column.
        /// </summary>
        [JsonProperty("cel_expression")]
        [STJS.JsonPropertyName("cel_expression")]
        public string CelExpression { get; set; }
    }
}
