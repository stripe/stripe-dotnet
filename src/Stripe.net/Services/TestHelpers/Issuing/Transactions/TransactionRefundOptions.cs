// File generated from our OpenAPI spec
namespace Stripe.TestHelpers.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class TransactionRefundOptions : BaseOptions
    {
        /// <summary>
        /// Details about ATM activity to simulate on the refund Transaction. Omitted or null fields
        /// fall back to the original Transaction's <c>atm_data</c>. Only allowed when the original
        /// Transaction's <c>merchant_data.category</c> is <c>automated_cash_disburse</c>.
        /// </summary>
        [JsonProperty("atm_data")]
        [STJS.JsonPropertyName("atm_data")]
        public TransactionAtmDataOptions AtmData { get; set; }

        /// <summary>
        /// The total amount to attempt to refund. This amount is in the provided currency, or
        /// defaults to the cards currency, and in the <a
        /// href="https://docs.stripe.com/currencies#zero-decimal">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("refund_amount")]
        [STJS.JsonPropertyName("refund_amount")]
        public long? RefundAmount { get; set; }
    }
}
