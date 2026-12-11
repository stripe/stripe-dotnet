// File generated from our OpenAPI spec
namespace Stripe
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItemsOptions : INestedOptions, IHasSetTracking
    {
        private List<InvoiceRenderingTemplateRenderingSettingsLineItemsColumnOptions> columns;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// The complete ordered column list, up to ten columns including description, quantity,
        /// unit_price, tax, and amount exactly once each. Match existing columns by key; omitted
        /// custom columns are removed. Omit to preserve settings, or pass an empty string to
        /// restore the default table. Empty lists are rejected.
        /// </summary>
        [JsonProperty("columns", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("columns")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public List<InvoiceRenderingTemplateRenderingSettingsLineItemsColumnOptions> Columns
        {
            get => this.columns;
            set
            {
                this.columns = value;
                this.SetTracker.Track();
            }
        }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
