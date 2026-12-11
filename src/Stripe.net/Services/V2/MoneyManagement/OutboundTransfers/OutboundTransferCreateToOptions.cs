// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OutboundTransferCreateToOptions : INestedOptions
    {
        /// <summary>
        /// Describes the currency to send to the recipient. If included, this currency must match a
        /// currency supported by the payout method. Can be omitted in the following cases: - payout
        /// method only supports one currency - payout method supports multiple currencies and one
        /// of the currencies matches the FA currency - payout method supports multiple currencies
        /// and one of the currencies matches the presentment currency Note - when both FA currency
        /// and presentment currency are supported, we pick the FA currency to minimize FX.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The payout method which the OutboundTransfer uses to send payout.
        /// </summary>
        [JsonProperty("payout_method")]
        [STJS.JsonPropertyName("payout_method")]
        public string PayoutMethod { get; set; }

        /// <summary>
        /// Payout method options for the OutboundTransfer.
        /// </summary>
        [JsonProperty("payout_method_options")]
        [STJS.JsonPropertyName("payout_method_options")]
        public OutboundTransferCreateToPayoutMethodOptionsOptions PayoutMethodOptions { get; set; }
    }
}
