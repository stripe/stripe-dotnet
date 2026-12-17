// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractCancelTermOptions : INestedOptions
    {
        /// <summary>
        /// Whether Stripe prorates charges for partial service periods of this term:
        /// <c>prorated</c> or <c>none</c>. If you omit it, Stripe uses the top-level
        /// <c>proration_behavior</c> of the request.
        /// One of: <c>none</c>, or <c>prorated</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("proration_behavior")]
        [STJS.JsonPropertyName("proration_behavior")]
        public string ProrationBehavior { get; set; }

        /// <summary>
        /// The term that this setting applies to, by ID or <c>lookup_key</c>.
        /// </summary>
        [JsonProperty("term")]
        [STJS.JsonPropertyName("term")]
        public ContractCancelTermTermOptions Term { get; set; }
    }
}
