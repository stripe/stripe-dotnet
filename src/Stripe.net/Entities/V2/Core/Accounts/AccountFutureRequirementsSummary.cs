// File generated from our OpenAPI spec
namespace Stripe.V2.Core
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class AccountFutureRequirementsSummary : StripeEntity<AccountFutureRequirementsSummary>
    {
        /// <summary>
        /// The soonest deadline across the Account's requirements: <c>status</c> is the strictest
        /// current status of all requirements, and <c>time</c> is the soonest time a requirement
        /// can impact the Account.
        /// </summary>
        [JsonProperty("minimum_deadline")]
        [STJS.JsonPropertyName("minimum_deadline")]
        public AccountFutureRequirementsSummaryMinimumDeadline MinimumDeadline { get; set; }
    }
}
