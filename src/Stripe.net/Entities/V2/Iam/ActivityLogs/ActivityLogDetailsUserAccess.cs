// File generated from our OpenAPI spec
namespace Stripe.V2.Iam
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ActivityLogDetailsUserAccess : StripeEntity<ActivityLogDetailsUserAccess>
    {
        /// <summary>
        /// Dashboard client details for the user access action.
        /// </summary>
        [JsonProperty("dashboard_client")]
        [STJS.JsonPropertyName("dashboard_client")]
        public ActivityLogDetailsUserAccessDashboardClient DashboardClient { get; set; }

        /// <summary>
        /// Reason for denied user access. Only set for user_access_denied actions.
        /// One of: <c>invalid_credentials</c>, <c>invalid_two_step_authentication_code</c>, or
        /// <c>rate_limited</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("denial_reason")]
        [STJS.JsonPropertyName("denial_reason")]
        public string DenialReason { get; set; }

        /// <summary>
        /// Timestamp when the user access expires.
        /// </summary>
        [JsonProperty("expires_at")]
        [STJS.JsonPropertyName("expires_at")]
        public DateTime ExpiresAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Network details for the user access action.
        /// </summary>
        [JsonProperty("network")]
        [STJS.JsonPropertyName("network")]
        public ActivityLogDetailsUserAccessNetwork Network { get; set; }

        /// <summary>
        /// Risk details for the user access action.
        /// </summary>
        [JsonProperty("risk")]
        [STJS.JsonPropertyName("risk")]
        public ActivityLogDetailsUserAccessRisk Risk { get; set; }

        /// <summary>
        /// Roles associated with the user access action.
        /// </summary>
        [JsonProperty("roles")]
        [STJS.JsonPropertyName("roles")]
        public List<string> Roles { get; set; }

        /// <summary>
        /// Surface where the user access action started.
        /// One of: <c>dashboard</c>, <c>embedded</c>, or <c>express</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("surface")]
        [STJS.JsonPropertyName("surface")]
        public string Surface { get; set; }
    }
}
