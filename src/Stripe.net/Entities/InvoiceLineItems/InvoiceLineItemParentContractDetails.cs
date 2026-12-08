// File generated from our OpenAPI spec
namespace Stripe
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceLineItemParentContractDetails : StripeEntity<InvoiceLineItemParentContractDetails>
    {
        /// <summary>
        /// The contract that generated this line item.
        /// </summary>
        [JsonProperty("contract")]
        [STJS.JsonPropertyName("contract")]
        public string Contract { get; set; }

        /// <summary>
        /// The invoice item that generated this line item.
        /// </summary>
        [JsonProperty("invoice_item")]
        [STJS.JsonPropertyName("invoice_item")]
        public string InvoiceItem { get; set; }

        /// <summary>
        /// The saved source term followed by applied override terms, or null when references were
        /// not recorded.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public List<InvoiceLineItemParentContractDetailsTerm> Terms { get; set; }
    }
}
