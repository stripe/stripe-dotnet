// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A pricing experiment assignment records the Price that a visitor receives from a pricing
    /// experiment. Pass its ID to Checkout Session creation so the purchase counts toward the
    /// experiment's results.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PricingExperimentAssignment : StripeEntity<PricingExperimentAssignment>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object. Pass to Checkout Session creation as
        /// <c>pricing_experiment_assignment</c>.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Whether the visitor is enrolled in the experiment. When <c>false</c>,
        /// <c>resolved_price</c> is the experiment's control Price and purchases don't count toward
        /// results.
        /// </summary>
        [JsonProperty("is_qualified")]
        [STJS.JsonPropertyName("is_qualified")]
        public bool IsQualified { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// ID of the pricing experiment this assignment belongs to.
        /// </summary>
        [JsonProperty("pricing_experiment")]
        [STJS.JsonPropertyName("pricing_experiment")]
        public string PricingExperiment { get; set; }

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
        [JsonProperty("resolved_price")]
        [STJS.JsonPropertyName("resolved_price")]
        public Price ResolvedPrice { get; set; }
    }
}
