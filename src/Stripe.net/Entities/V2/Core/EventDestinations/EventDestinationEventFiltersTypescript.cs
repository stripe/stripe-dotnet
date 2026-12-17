// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class EventDestinationEventFiltersTypescript : StripeEntity<EventDestinationEventFiltersTypescript>
    {
        /// <summary>
        /// TypeScript expression evaluated against the thin event. Must return a boolean.
        /// </summary>
        [JsonProperty("source")]
        [STJS.JsonPropertyName("source")]
        public string Source { get; set; }
    }
}
