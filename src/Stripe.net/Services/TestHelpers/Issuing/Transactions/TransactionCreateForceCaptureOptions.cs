// File generated from our OpenAPI spec
namespace Stripe.TestHelpers.Issuing
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class TransactionCreateForceCaptureOptions : BaseOptions
    {
        /// <summary>
        /// The total amount to attempt to capture. This amount is in the provided currency, or
        /// defaults to the cards currency, and in the <a
        /// href="https://docs.stripe.com/currencies#zero-decimal">smallest currency unit</a>.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// Details about ATM activity to simulate. Only allowed when <c>merchant_data.category</c>
        /// is <c>automated_cash_disburse</c>.
        /// </summary>
        [JsonProperty("atm_data")]
        [STJS.JsonPropertyName("atm_data")]
        public TransactionAtmDataOptions AtmData { get; set; }

        /// <summary>
        /// Card associated with this transaction.
        /// </summary>
        [JsonProperty("card")]
        [STJS.JsonPropertyName("card")]
        public string Card { get; set; }

        /// <summary>
        /// The currency of the capture. If not provided, defaults to the currency of the card.
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// Exchange rate from merchant amount to cardholder amount, expressed in minor units. Must
        /// be finite and positive for different currencies. Matching currencies ignore the supplied
        /// numeric rate and use 1.0. The supplied amount remains the merchant amount.
        /// </summary>
        [JsonProperty("merchant_amount_exchange_rate")]
        [STJS.JsonPropertyName("merchant_amount_exchange_rate")]
        public decimal? MerchantAmountExchangeRate { get; set; }

        /// <summary>
        /// Details about the seller (grocery store, e-commerce website, etc.) where the card
        /// authorization happened.
        /// </summary>
        [JsonProperty("merchant_data")]
        [STJS.JsonPropertyName("merchant_data")]
        public TransactionMerchantDataOptions MerchantData { get; set; }

        /// <summary>
        /// Details about the transaction, such as processing dates, set by the card network.
        /// </summary>
        [JsonProperty("network_data")]
        [STJS.JsonPropertyName("network_data")]
        public TransactionNetworkDataOptions NetworkData { get; set; }

        /// <summary>
        /// Additional purchase information that is optionally provided by the merchant.
        /// </summary>
        [JsonProperty("purchase_details")]
        [STJS.JsonPropertyName("purchase_details")]
        public TransactionPurchaseDetailsOptions PurchaseDetails { get; set; }

        /// <summary>
        /// Synthetic settlement values for this purchase force capture. If omitted, defaults to the
        /// final signed transaction amount, transaction currency, and effective
        /// merchant-to-cardholder exchange rate. Supply all three fields to override. This does not
        /// create a settlement or change funding.
        /// </summary>
        [JsonProperty("settlement_details")]
        [STJS.JsonPropertyName("settlement_details")]
        public TransactionSettlementDetailsOptions SettlementDetails { get; set; }
    }
}
