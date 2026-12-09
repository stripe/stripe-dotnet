// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountUpdateTaxInformationRequirementsUsW8OrW9Options : INestedOptions
    {
        /// <summary>
        /// Whether to block payouts until collection is complete. Defaults to false; currently has
        /// no effect.
        /// </summary>
        [JsonProperty("block_payouts")]
        [STJS.JsonPropertyName("block_payouts")]
        public bool? BlockPayouts { get; set; }

        /// <summary>
        /// Whether to enroll in W-8/W-9 collection. Setting this to true creates or reuses a tax
        /// information request. Setting this to false disables enrollment and discards a pending
        /// request, preserving completed requests.
        /// </summary>
        [JsonProperty("requested")]
        [STJS.JsonPropertyName("requested")]
        public bool? Requested { get; set; }
    }
}
