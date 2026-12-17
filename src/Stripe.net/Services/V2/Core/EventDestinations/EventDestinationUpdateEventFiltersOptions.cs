// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class EventDestinationUpdateEventFiltersOptions : INestedOptions
    {
        /// <summary>
        /// The language of the filter expression.
        /// </summary>
        [JsonProperty("language")]
        [STJS.JsonPropertyName("language")]
        public string Language { get; set; }

        /// <summary>
        /// The TypeScript expression. Present when language is typescript.
        /// </summary>
        [JsonProperty("typescript")]
        [STJS.JsonPropertyName("typescript")]
        public EventDestinationUpdateEventFiltersTypescriptOptions Typescript { get; set; }
    }
}
