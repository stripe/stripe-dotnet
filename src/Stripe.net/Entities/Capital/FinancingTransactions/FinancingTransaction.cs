// File generated from our OpenAPI spec
namespace Stripe.Capital
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// This is an object representing the details of a transaction on a Capital financing
    /// object.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class FinancingTransaction : StripeEntity<FinancingTransaction>, IHasId, IHasObject
    {
        /// <summary>
        /// A unique identifier for the financing transaction object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// The object type: financing_transaction.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The ID of the merchant associated with this financing transaction.
        /// </summary>
        [JsonProperty("account")]
        [STJS.JsonPropertyName("account")]
        public string Account { get; set; }

        /// <summary>
        /// Time at which the financing transaction was created. Given in seconds since unix epoch.
        /// </summary>
        [JsonProperty("created_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime CreatedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// This is an object representing a transaction on a Capital financing offer.
        /// </summary>
        [JsonProperty("details")]
        [STJS.JsonPropertyName("details")]
        public FinancingTransactionDetails Details { get; set; }

        /// <summary>
        /// The Capital financing offer for this financing transaction.
        /// </summary>
        [JsonProperty("financing_offer")]
        [STJS.JsonPropertyName("financing_offer")]
        public string FinancingOffer { get; set; }

        /// <summary>
        /// The Capital transaction object that predates the Financing Transactions API and
        /// corresponds with the balance transaction that was created as a result of this financing
        /// transaction.
        /// </summary>
        [JsonProperty("legacy_balance_transaction_source")]
        [STJS.JsonPropertyName("legacy_balance_transaction_source")]
        public string LegacyBalanceTransactionSource { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The type of the financing transaction.
        /// One of: <c>payment</c>, <c>payout</c>, or <c>reversal</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// A human-friendly description of the financing transaction.
        /// </summary>
        [JsonProperty("user_facing_description")]
        [STJS.JsonPropertyName("user_facing_description")]
        public string UserFacingDescription { get; set; }
    }
}
