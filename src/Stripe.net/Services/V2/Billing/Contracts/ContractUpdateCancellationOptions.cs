// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateCancellationOptions : INestedOptions
    {
        /// <summary>
        /// Set <c>type</c> to <c>none</c> to remove a pending cancellation. Omission leaves it
        /// unchanged.
        /// </summary>
        [JsonProperty("effective_at")]
        [STJS.JsonPropertyName("effective_at")]
        public ContractUpdateCancellationEffectiveAtOptions EffectiveAt { get; set; }
    }
}
