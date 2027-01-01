// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class V2MoneyManagementInboundTransferAvailableEventData : StripeEntity<V2MoneyManagementInboundTransferAvailableEventData>
    {
        /// <summary>
        /// The ID of the Transaction that credited the InboundTransfer's funds to the
        /// FinancialAccount.
        /// </summary>
        [JsonProperty("transaction_id")]
        [STJS.JsonPropertyName("transaction_id")]
        public string TransactionId { get; set; }
    }
}
