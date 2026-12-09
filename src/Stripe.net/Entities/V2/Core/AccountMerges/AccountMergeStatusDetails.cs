// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountMergeStatusDetails : StripeEntity<AccountMergeStatusDetails>
    {
        /// <summary>
        /// A machine-readable code that explains the current merge status.
        /// One of: <c>determining_status</c>, <c>ineligible</c>, <c>preparing_credentials</c>, or
        /// <c>unresolved_errors</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("code")]
        [STJS.JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// The action the user can take, if any, to proceed with the merge.
        /// One of: <c>no_resolution</c>, or <c>resolve_errors</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("resolution")]
        [STJS.JsonPropertyName("resolution")]
        public string Resolution { get; set; }
    }
}
