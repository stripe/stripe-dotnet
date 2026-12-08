// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PricingExperimentVariant : StripeEntity<PricingExperimentVariant>
    {
        /// <summary>
        /// Share of visitors assigned this variant, from 0.0 to 100.0.
        /// </summary>
        [JsonProperty("allocation_percent")]
        [STJS.JsonPropertyName("allocation_percent")]
        public decimal AllocationPercent { get; set; }

        /// <summary>
        /// The variant's name.
        /// One of: <c>control</c>, or <c>treatment</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Prices define the unit cost, currency, and (optional) billing cycle for both recurring
        /// and one-time purchases of products. <a
        /// href="https://docs.stripe.com/api#products">Products</a> help you track inventory or
        /// provisioning, and prices help you track payment terms. Different physical goods or
        /// levels of service should be represented by products, and pricing options should be
        /// represented by prices. This approach lets you change prices without having to change
        /// your provisioning scheme.
        ///
        /// For example, you might have a single "gold" product that has prices for $10/month,
        /// $100/year, and €9 once.
        ///
        /// Related guides: <a
        /// href="https://docs.stripe.com/billing/subscriptions/set-up-subscription">Set up a
        /// subscription</a>, <a href="https://docs.stripe.com/billing/invoices/create">create an
        /// invoice</a>, and more about <a
        /// href="https://docs.stripe.com/products-prices/overview">products and prices</a>.
        /// </summary>
        [JsonProperty("price")]
        [STJS.JsonPropertyName("price")]
        public Price Price { get; set; }
    }
}
