// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class IntentActionSubscribe : StripeEntity<IntentActionSubscribe>
    {
        /// <summary>
        /// Allows users to override the collect at behavior.
        /// One of: <c>next_billing_date</c>, or <c>on_effective_at</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("collect_at")]
        [STJS.JsonPropertyName("collect_at")]
        public string CollectAt { get; set; }

        /// <summary>
        /// When the subscribe action takes effect. If not specified, the default behavior is
        /// on_reserve.
        /// </summary>
        [JsonProperty("effective_at")]
        [STJS.JsonPropertyName("effective_at")]
        public IntentActionSubscribeEffectiveAt EffectiveAt { get; set; }

        /// <summary>
        /// Details for subscribing to a Pricing Plan.
        /// </summary>
        [JsonProperty("pricing_plan_subscription_details")]
        [STJS.JsonPropertyName("pricing_plan_subscription_details")]
        public IntentActionSubscribePricingPlanSubscriptionDetails PricingPlanSubscriptionDetails { get; set; }

        /// <summary>
        /// Details for subscribing to a subscription.
        /// </summary>
        [JsonProperty("subscription_details")]
        [STJS.JsonPropertyName("subscription_details")]
        public IntentActionSubscribeSubscriptionDetails SubscriptionDetails { get; set; }

        /// <summary>
        /// Type of the action details.
        /// One of: <c>pricing_plan_subscription_details</c>, or <c>subscription_details</c>.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
