// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ReaderConfirmConfigSurchargeConsentOptions : INestedOptions
    {
        /// <summary>
        /// Whether to collect consent for surcharging.
        /// One of: <c>disabled</c>, or <c>enabled</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("collection")]
        [STJS.JsonPropertyName("collection")]
        public string Collection { get; set; }

        /// <summary>
        /// The notice to display to the customer when collecting consent for surcharging.
        /// </summary>
        [JsonProperty("notice")]
        [STJS.JsonPropertyName("notice")]
        public string Notice { get; set; }

        /// <summary>
        /// The simulated consent result. Only available for simulated readers in a sandbox with
        /// consent collection enabled.
        /// One of: <c>accepted</c>, <c>declined</c>, or <c>timeout</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("simulated_result")]
        [STJS.JsonPropertyName("simulated_result")]
        public string SimulatedResult { get; set; }
    }
}
