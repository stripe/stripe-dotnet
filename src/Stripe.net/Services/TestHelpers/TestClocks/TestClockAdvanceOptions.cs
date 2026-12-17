// File generated from our OpenAPI spec
namespace Stripe.TestHelpers
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class TestClockAdvanceOptions : BaseOptions
    {
        /// <summary>
        /// The time to advance the test clock. Must be after the test clock's current frozen time.
        /// Cannot be more than two intervals in the future from the shortest subscription in this
        /// test clock. If the test clock has no subscriptions, subscription schedules or other
        /// objects that bill on a recurring interval, it cannot be more than six years (72 months)
        /// in the future.
        /// </summary>
        [JsonProperty("frozen_time")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("frozen_time")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? FrozenTime { get; set; }
    }
}
