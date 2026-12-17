// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsOptions : INestedOptions, IHasSetTracking
    {
        private InvoiceRenderingTemplateRenderingSettingsLineItemsOptions lineItems;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// Rendering settings for the invoice PDF.
        /// </summary>
        [JsonProperty("invoice_pdf")]
        [STJS.JsonPropertyName("invoice_pdf")]
        public InvoiceRenderingTemplateRenderingSettingsInvoicePdfOptions InvoicePdf { get; set; }

        /// <summary>
        /// Rendering settings for invoice line items.
        /// </summary>
        [JsonProperty("line_items", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("line_items")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public InvoiceRenderingTemplateRenderingSettingsLineItemsOptions LineItems
        {
            get => this.lineItems;
            set
            {
                this.lineItems = value;
                this.SetTracker.Track();
            }
        }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
