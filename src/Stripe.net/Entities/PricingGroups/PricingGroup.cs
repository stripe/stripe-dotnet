// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A platform-owned group of accounts that inherit a pricing configuration.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PricingGroup : StripeEntity<PricingGroup>, IHasId, IHasObject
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
        /// Name of the group. Default groups are named Default.
        /// </summary>
        [JsonProperty("display_name")]
        [STJS.JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Product pricing governed by this group.
        /// One of: <c>instant_payouts</c>, or <c>payments</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("pricing_type")]
        [STJS.JsonPropertyName("pricing_type")]
        public string PricingType { get; set; }

        /// <summary>
        /// ID of the pricing configuration assigned to this group. Null if no configuration is
        /// assigned or its ID is unavailable.
        /// </summary>
        [JsonProperty("profile_config")]
        [STJS.JsonPropertyName("profile_config")]
        public string ProfileConfig { get; set; }

        /// <summary>
        /// Kind of pricing group.
        /// One of: <c>default</c>, or <c>named</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
