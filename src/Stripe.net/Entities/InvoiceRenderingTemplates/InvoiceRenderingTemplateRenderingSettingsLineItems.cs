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

        /// <summary>
        /// The saved boolean CEL expression for hiding zero-amount lines. Null when unset.
        /// </summary>
        [JsonProperty("hidden_if_zero")]
        [STJS.JsonPropertyName("hidden_if_zero")]
        public string HiddenIfZero { get; set; }

        /// <summary>
        /// The saved summary policies, applied in order. Null when unset.
        /// </summary>
        [JsonProperty("summary_items")]
        [STJS.JsonPropertyName("summary_items")]
        public List<InvoiceRenderingTemplateRenderingSettingsLineItemsSummaryItem> SummaryItems { get; set; }
    }
}
