// File generated from our OpenAPI spec
namespace Stripe.Tax
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class CalculationShippingCostOptions : INestedOptions
    {
        /// <summary>
        /// A non-negative integer in the <a
        /// href="https://docs.stripe.com/currencies#minor-units">smallest currency unit</a>
        /// representing the shipping charge. If <c>tax_behavior=inclusive</c>, then this amount
        /// includes taxes. Otherwise, taxes are calculated on top of this amount.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// If provided, the <a href="https://docs.stripe.com/api/shipping_rates/object">shipping
        /// rate</a>'s <c>amount</c>, <c>tax_code</c> and <c>tax_behavior</c> are used. If you
        /// provide a shipping rate, then you cannot pass the <c>amount</c>, <c>tax_code</c>, or
        /// <c>tax_behavior</c> parameters.
        /// </summary>
        [JsonProperty("shipping_rate")]
        [STJS.JsonPropertyName("shipping_rate")]
        public string ShippingRate { get; set; }

        /// <summary>
        /// Specifies whether the <c>amount</c> includes taxes. If <c>tax_behavior=inclusive</c>,
        /// then the amount includes taxes. Defaults to <c>exclusive</c>.
        /// One of: <c>exclusive</c>, or <c>inclusive</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("tax_behavior")]
        [STJS.JsonPropertyName("tax_behavior")]
        public string TaxBehavior { get; set; }

        /// <summary>
        /// The <a href="https://docs.stripe.com/tax/tax-categories">tax code</a> used to calculate
        /// tax on shipping. If not provided, the default shipping tax code from your <a
        /// href="https://dashboard.stripe.com/settings/tax">Tax Settings</a> is used.
        /// </summary>
        [JsonProperty("tax_code")]
        [STJS.JsonPropertyName("tax_code")]
        public string TaxCode { get; set; }
    }
}
