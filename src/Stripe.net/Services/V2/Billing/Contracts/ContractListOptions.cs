// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractListOptions : V2.ListOptions
    {
        /// <summary>
        /// Only return contracts for this customer, for example <c>cus_123</c>.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// Extra data to add to the response. The response doesn't contain the contract's terms or
        /// billing settings unless you include them. For example, pass <c>include: ["terms"]</c> to
        /// get the terms.
        /// One of: <c>billing_settings</c>, or <c>terms</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("include")]
        [STJS.JsonPropertyName("include")]
        public List<string> Include { get; set; }
    }
}
