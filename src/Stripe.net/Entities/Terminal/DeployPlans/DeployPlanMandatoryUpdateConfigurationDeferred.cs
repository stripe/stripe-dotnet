// File generated from our OpenAPI spec
namespace Stripe.Terminal
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class DeployPlanMandatoryUpdateConfigurationDeferred : StripeEntity<DeployPlanMandatoryUpdateConfigurationDeferred>
    {
        /// <summary>
        /// A timestamp (measured in seconds since the Unix epoch) representing when the updates
        /// should be enforced.
        /// </summary>
        [JsonProperty("mandatory_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("mandatory_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime MandatoryAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
