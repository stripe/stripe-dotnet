// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class AccountControllerOptions : INestedOptions
    {
        /// <summary>
        /// A hash of configuration describing the Connect application that controls the account.
        /// </summary>
        [JsonProperty("application")]
        [STJS.JsonPropertyName("application")]
        public AccountControllerApplicationOptions Application { get; set; }

        /// <summary>
        /// Properties of the account's dashboard.
        /// </summary>
        [JsonProperty("dashboard")]
        [STJS.JsonPropertyName("dashboard")]
        public AccountControllerDashboardOptions Dashboard { get; set; }

        /// <summary>
        /// A hash of configuration for who pays Stripe fees for product usage on this account.
        /// </summary>
        [JsonProperty("fees")]
        [STJS.JsonPropertyName("fees")]
        public AccountControllerFeesOptions Fees { get; set; }

        /// <summary>
        /// A hash of configuration for products that have negative balance liability, and whether
        /// Stripe or a Connect application is responsible for them.
        /// </summary>
        [JsonProperty("losses")]
        [STJS.JsonPropertyName("losses")]
        public AccountControllerLossesOptions Losses { get; set; }

        /// <summary>
        /// Who collects updated information when the account's requirements are due or change.
        /// Defaults to <c>stripe</c>. Setting this to <c>application</c> can require you to
        /// acknowledge responsibility for collecting requirements in your <a
        /// href="https://dashboard.stripe.com/settings/connect/platform-profile">Platform
        /// profile</a> before you create the account.
        /// One of: <c>application</c>, or <c>stripe</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("requirement_collection")]
        [STJS.JsonPropertyName("requirement_collection")]
        public string RequirementCollection { get; set; }

        /// <summary>
        /// A hash of configuration for Stripe-hosted dashboards.
        /// </summary>
        [JsonProperty("stripe_dashboard")]
        [STJS.JsonPropertyName("stripe_dashboard")]
        public AccountControllerStripeDashboardOptions StripeDashboard { get; set; }
    }
}
