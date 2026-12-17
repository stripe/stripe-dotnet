// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class QuotePreviewInvoiceParentContractDetails : StripeEntity<QuotePreviewInvoiceParentContractDetails>
    {
        /// <summary>
        /// The reason the contract generated this invoice.
        /// One of: <c>activate</c>, <c>cancel</c>, <c>cycle</c>, or <c>update</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("billing_reason")]
        [STJS.JsonPropertyName("billing_reason")]
        public string BillingReason { get; set; }

        /// <summary>
        /// The contract that generated this invoice.
        /// </summary>
        [JsonProperty("contract")]
        [STJS.JsonPropertyName("contract")]
        public string Contract { get; set; }
    }
}
