// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A quantity change records the number of units of a licensed <c>recurring_price</c> term
    /// from a point in time. For example, if a customer starts with 50 seats and later adds 10
    /// seats, the term has two quantity changes: 50 from the term's start, and 60 from the time
    /// that the customer added the seats.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTermQuantityChange : StripeEntity<ContractTermQuantityChange>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the quantity change.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The ID of the contract that the term belongs to.
        /// </summary>
        [JsonProperty("contract")]
        [STJS.JsonPropertyName("contract")]
        public string Contract { get; set; }

        /// <summary>
        /// Time at which the quantity change was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// The time from which <c>quantity</c> applies.
        /// </summary>
        [JsonProperty("effective_at")]
        [STJS.JsonPropertyName("effective_at")]
        public DateTime EffectiveAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The number of units from <c>effective_at</c>, as a decimal string. For example,
        /// <c>"60"</c> for 60 seats.
        /// </summary>
        [JsonProperty("quantity")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("quantity")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// The ID of the <c>recurring_price</c> term that the quantity change belongs to.
        /// </summary>
        [JsonProperty("term")]
        [STJS.JsonPropertyName("term")]
        public string Term { get; set; }
    }
}
