// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InboundTransferFromPaymentMethod : StripeEntity<InboundTransferFromPaymentMethod>
    {
        /// <summary>
        /// The type of PaymentMethod used to create the InboundTransfer. Clients should tolerate
        /// future values.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// The ID of the US bank account credential debited for this InboundTransfer, for example
        /// <c>usba_...</c>.
        /// </summary>
        [JsonProperty("us_bank_account")]
        [STJS.JsonPropertyName("us_bank_account")]
        public string UsBankAccount { get; set; }
    }
}
