// File generated from our OpenAPI spec
namespace Stripe.Tax
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A Tax Calculation Line Item represents a single item in a tax calculation.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CalculationLineItem : StripeEntity<CalculationLineItem>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The line item amount in the <a
        /// href="https://docs.stripe.com/currencies#minor-units">smallest currency unit</a>. If
        /// <c>tax_behavior=inclusive</c>, then this amount includes taxes. Otherwise, taxes were
        /// calculated on top of this amount.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// The amount of tax calculated for this line item, in the <a
        /// href="https://docs.stripe.com/currencies#minor-units">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("amount_tax")]
        [STJS.JsonPropertyName("amount_tax")]
        public long AmountTax { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Indicates the line item represents a performance where the venue location might
        /// determine the tax, not the customer address. Leave empty if the tax code doesn't require
        /// a tax location. If you provide this value for tax codes with an <c>optional</c> location
        /// requirement, it overrides the customer address.
        /// </summary>
        [JsonProperty("performance_location")]
        [STJS.JsonPropertyName("performance_location")]
        public string PerformanceLocation { get; set; }

        /// <summary>
        /// The address of the location where this line item's event or service takes place.
        /// Depending on the <a href="https://stripe.com/tax/tax-codes">tax code</a>, providing a
        /// performance location is required, optional, or not supported. Use this to provide the
        /// address inline without pre-creating a <a
        /// href="https://stripe.com/api/tax/location">TaxLocation</a> object. Can't be used with
        /// <c>performance_location</c>.
        /// </summary>
        [JsonProperty("performance_location_details")]
        [STJS.JsonPropertyName("performance_location_details")]
        public CalculationLineItemPerformanceLocationDetails PerformanceLocationDetails { get; set; }

        /// <summary>
        /// The ID of an existing <a href="https://docs.stripe.com/api/products/object">Product</a>.
        /// </summary>
        [JsonProperty("product")]
        [STJS.JsonPropertyName("product")]
        public string Product { get; set; }

        /// <summary>
        /// The number of units of the item being purchased. For reversals, this is the quantity
        /// reversed.
        /// </summary>
        [JsonProperty("quantity")]
        [STJS.JsonPropertyName("quantity")]
        public long Quantity { get; set; }

        /// <summary>
        /// A custom identifier for this line item.
        /// </summary>
        [JsonProperty("reference")]
        [STJS.JsonPropertyName("reference")]
        public string Reference { get; set; }

        /// <summary>
        /// Specifies whether the <c>amount</c> includes taxes. If <c>tax_behavior=inclusive</c>,
        /// then the amount includes taxes.
        /// One of: <c>exclusive</c>, or <c>inclusive</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("tax_behavior")]
        [STJS.JsonPropertyName("tax_behavior")]
        public string TaxBehavior { get; set; }

        /// <summary>
        /// Detailed account of taxes relevant to this line item.
        /// </summary>
        [JsonProperty("tax_breakdown")]
        [STJS.JsonPropertyName("tax_breakdown")]
        public List<CalculationLineItemTaxBreakdown> TaxBreakdown { get; set; }

        /// <summary>
        /// The <a href="https://docs.stripe.com/tax/tax-categories">tax code</a> ID used for this
        /// resource.
        /// </summary>
        [JsonProperty("tax_code")]
        [STJS.JsonPropertyName("tax_code")]
        public string TaxCode { get; set; }
    }
}
