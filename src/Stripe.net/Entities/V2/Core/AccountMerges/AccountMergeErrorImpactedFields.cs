// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountMergeErrorImpactedFields : StripeEntity<AccountMergeErrorImpactedFields>
    {
        /// <summary>
        /// The field path or metadata key on the source.
        /// </summary>
        [JsonProperty("source_field")]
        [STJS.JsonPropertyName("source_field")]
        public string SourceField { get; set; }

        /// <summary>
        /// The field path or metadata key on the target Account.
        /// </summary>
        [JsonProperty("target_field")]
        [STJS.JsonPropertyName("target_field")]
        public string TargetField { get; set; }
    }
}
