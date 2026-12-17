// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ReaderDeploymentDetailsOptions : INestedOptions
    {
        /// <summary>
        /// Filters readers by deployment completion status.
        /// One of: <c>deferred_battery_insufficient</c>, <c>deferred_user</c>,
        /// <c>failed_download</c>, <c>failed_install</c>, <c>failed_unknown</c>, <c>pending</c>,
        /// <c>served</c>, or <c>success</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("completion_statuses")]
        [STJS.JsonPropertyName("completion_statuses")]
        public List<string> CompletionStatuses { get; set; }
    }
}
