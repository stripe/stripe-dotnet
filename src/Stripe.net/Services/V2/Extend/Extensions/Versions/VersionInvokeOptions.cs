// File generated from our OpenAPI spec
namespace Stripe.V2.Extend.Extensions
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class VersionInvokeOptions : BaseOptions
    {
        /// <summary>
        /// Input to pass to the invoke method. Must satisfy the version's input schema.
        /// </summary>
        [JsonProperty("input")]
        [STJS.JsonPropertyName("input")]
        public Dictionary<string, object> Input { get; set; }
    }
}
