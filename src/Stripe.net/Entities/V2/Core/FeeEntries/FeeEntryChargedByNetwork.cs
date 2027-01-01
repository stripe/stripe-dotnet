// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class FeeEntryChargedByNetwork : StripeEntity<FeeEntryChargedByNetwork>
    {
        /// <summary>
        /// The card brand for this network cost, e.g. <c>visa</c>, <c>mastercard</c>, <c>amex</c>,
        /// <c>cartes_bancaires</c> or <c>unknown</c>. The list of values is non-exhaustive. Null
        /// for network fees that aren't tied to a card brand.
        /// </summary>
        [JsonProperty("card_brand")]
        [STJS.JsonPropertyName("card_brand")]
        public string CardBrand { get; set; }

        /// <summary>
        /// The human-readable network plan name, matching the Cost+ IC+ report. This is a display
        /// string, not a stable identifier.
        /// </summary>
        [JsonProperty("cost_plan_name")]
        [STJS.JsonPropertyName("cost_plan_name")]
        public string CostPlanName { get; set; }

        /// <summary>
        /// The category of network cost. Currently populated only for IC+ network costs.
        /// One of: <c>card_scheme</c>, <c>discount</c>, <c>interchange</c>, or
        /// <c>non_transactional_card_scheme</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("cost_type")]
        [STJS.JsonPropertyName("cost_type")]
        public string CostType { get; set; }

        /// <summary>
        /// Human-readable product name, e.g. "Card payments - Network fee".
        /// </summary>
        [JsonProperty("feature_name")]
        [STJS.JsonPropertyName("feature_name")]
        public string FeatureName { get; set; }
    }
}
