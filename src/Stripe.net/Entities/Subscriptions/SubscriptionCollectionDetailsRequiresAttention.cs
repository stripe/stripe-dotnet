// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class SubscriptionCollectionDetailsRequiresAttention : StripeEntity<SubscriptionCollectionDetailsRequiresAttention>
    {
        /// <summary>
        /// The invoice whose finalization failed and when it failed.
        /// </summary>
        [JsonProperty("failed_invoice_finalization")]
        [STJS.JsonPropertyName("failed_invoice_finalization")]
        public SubscriptionCollectionDetailsRequiresAttentionFailedInvoiceFinalization FailedInvoiceFinalization { get; set; }

        /// <summary>
        /// Reason collection requires attention.
        /// One of: <c>failed_invoice_finalization</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
