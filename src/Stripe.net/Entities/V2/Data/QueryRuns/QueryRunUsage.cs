// File generated from our OpenAPI spec
namespace Stripe.V2.Data
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class QueryRunUsage : StripeEntity<QueryRunUsage>
    {
        /// <summary>
        /// The number of usage units the run consumed. This is a non-negative integer. It is 0 for
        /// a run that failed or was canceled, and for a run that did no billable work, such as one
        /// served from the query engine's cache or one that returned no rows. It is independent of
        /// credits, trials, and rates.
        /// </summary>
        [JsonProperty("units")]
        [JsonConverter(typeof(Int64StringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("units")]
        public long Units { get; set; }
    }
}
