// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermPricingOverrideMultiply : StripeEntity<ContractTermPricingOverrideMultiply>
    {
        /// <summary>
        /// The number to multiply the original price by, as a decimal string. For example,
        /// <c>"0.85"</c> gives 15% off, and <c>"1.1"</c> adds 10%.
        /// </summary>
        [JsonProperty("factor")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("factor")]
        public decimal Factor { get; set; }
    }
}
