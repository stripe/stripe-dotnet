// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractBillingSettingsTax : StripeEntity<ContractBillingSettingsTax>
    {
        /// <summary>
        /// How Stripe calculates tax. With <c>automatic</c>, Stripe Tax calculates tax
        /// automatically based on the customer's information.
        /// One of: <c>automatic</c>, <c>manual</c>, or <c>off</c>.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
