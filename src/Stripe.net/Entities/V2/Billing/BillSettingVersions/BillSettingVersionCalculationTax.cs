// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class BillSettingVersionCalculationTax : StripeEntity<BillSettingVersionCalculationTax>
    {
        /// <summary>
        /// Determines how tax is calculated. Create and update requests accept "automatic" or
        /// "manual" and default to "manual".
        /// One of: <c>automatic</c>, <c>manual</c>, or <c>off</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
