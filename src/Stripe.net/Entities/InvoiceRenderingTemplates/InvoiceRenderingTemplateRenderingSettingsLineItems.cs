// File generated from our OpenAPI spec
namespace Stripe
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItems : StripeEntity<InvoiceRenderingTemplateRenderingSettingsLineItems>
    {
        /// <summary>
        /// The ordered line item columns. Null uses the default columns.
        /// </summary>
        [JsonProperty("columns")]
        [STJS.JsonPropertyName("columns")]
        public List<InvoiceRenderingTemplateRenderingSettingsLineItemsColumn> Columns { get; set; }
    }
}
