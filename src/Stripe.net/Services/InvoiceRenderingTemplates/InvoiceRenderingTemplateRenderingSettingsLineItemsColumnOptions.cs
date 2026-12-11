// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceRenderingTemplateRenderingSettingsLineItemsColumnOptions : INestedOptions, IHasSetTracking
    {
        private string label;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// Configuration for a custom column. Rejected for standard columns.
        /// </summary>
        [JsonProperty("custom_plain_text_cel")]
        [STJS.JsonPropertyName("custom_plain_text_cel")]
        public InvoiceRenderingTemplateRenderingSettingsLineItemsColumnCustomPlainTextCelOptions CustomPlainTextCel { get; set; }

        /// <summary>
        /// A unique key within this template's columns. Generated when omitted. Maximum 100 ASCII
        /// letters, digits, underscores, or hyphens.
        /// </summary>
        [JsonProperty("key")]
        [STJS.JsonPropertyName("key")]
        public string Key { get; set; }

        /// <summary>
        /// The column heading. Standard columns use the localized default heading when empty.
        /// Omission preserves an existing column's label. Custom columns require a nonempty label.
        /// </summary>
        [JsonProperty("label", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("label")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public string Label
        {
            get => this.label;
            set
            {
                this.label = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// The column type. Required for a new key; immutable for an existing key. Omit to retain
        /// the existing type.
        /// One of: <c>amount</c>, <c>custom_plain_text_cel</c>, <c>description</c>,
        /// <c>quantity</c>, <c>tax</c>, or <c>unit_price</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Tax defaults to auto, following invoice tax-display rules, and can be overridden with
        /// visible or hidden. Other columns default to visible and support visible or hidden.
        /// Omission preserves an existing column's visibility.
        /// One of: <c>auto</c>, <c>hidden</c>, or <c>visible</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("visibility")]
        [STJS.JsonPropertyName("visibility")]
        public string Visibility { get; set; }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
