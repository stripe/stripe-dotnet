// File generated from our OpenAPI spec
namespace Stripe.V2.Core.Accounts
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class MergeCreateOptions : BaseOptions
    {
        /// <summary>
        /// Whether to fill <c>null</c> fields on the target Account with corresponding values from
        /// the source when those fields would otherwise cause a conflict. If <c>true</c>, Stripe
        /// uses the source values, which may change the status of capabilities on the target
        /// Account. If <c>false</c>, Stripe reports those conflicts instead. Defaults to
        /// <c>false</c> for a new merge. If omitted when resubmitting a failed merge, Stripe uses
        /// the previously set value.
        /// </summary>
        [JsonProperty("populate_null_target_fields_from_source")]
        [STJS.JsonPropertyName("populate_null_target_fields_from_source")]
        public bool? PopulateNullTargetFieldsFromSource { get; set; }

        /// <summary>
        /// The source resource to merge onto the target Account.
        /// </summary>
        [JsonProperty("source")]
        [STJS.JsonPropertyName("source")]
        public MergeCreateSourceOptions Source { get; set; }
    }
}
