// File generated from our OpenAPI spec
namespace Stripe.V2.Iam
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ActivityLogDetailsStripeAccess : StripeEntity<ActivityLogDetailsStripeAccess>
    {
        /// <summary>
        /// The reason for granting Stripe access.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public ActivityLogDetailsStripeAccessReason Reason { get; set; }
    }
}
