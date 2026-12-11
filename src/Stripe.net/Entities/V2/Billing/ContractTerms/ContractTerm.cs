// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A term is one part of a contract's agreement. Each term has a <c>type</c>, and the
    /// attribute with the same name holds its details. For example, a term with <c>type:
    /// "recurring_price"</c> has its details in <c>recurring_price</c>. A
    /// <c>recurring_price</c> term bills a recurring price on a regular interval, such as 50
    /// seats at $20 per seat each month. A <c>scheduled_fee</c> term bills a product for
    /// amounts at times that you choose, such as a $5,000 setup fee. A <c>pricing_override</c>
    /// term changes the price of other terms for a period of time, such as 20% off for the
    /// first three months. Terms keep a display order, and new terms show first. Give a term a
    /// <c>lookup_key</c> so that you can refer to it by your own name instead of its ID.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class ContractTerm : StripeEntity<ContractTerm>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the term, for example <c>ctrm_123</c>. The ID stays the same when
        /// you update the term.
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
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Your own unique name for the term, for example <c>platform_fee</c>. You can use it
        /// instead of the term ID to refer to the term in requests. It's unique among all terms on
        /// the contract.
        /// </summary>
        [JsonProperty("lookup_key")]
        [STJS.JsonPropertyName("lookup_key")]
        public string LookupKey { get; set; }

        /// <summary>
        /// Set of <a href="https://stripe.com/docs/api/metadata">key-value pairs</a> that you can
        /// attach to an object.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Details of the pricing override. Present when <c>type</c> is <c>pricing_override</c>.
        /// </summary>
        [JsonProperty("pricing_override")]
        [STJS.JsonPropertyName("pricing_override")]
        public ContractTermPricingOverride PricingOverride { get; set; }

        /// <summary>
        /// Details of the recurring price. Present when <c>type</c> is <c>recurring_price</c>.
        /// </summary>
        [JsonProperty("recurring_price")]
        [STJS.JsonPropertyName("recurring_price")]
        public ContractTermRecurringPrice RecurringPrice { get; set; }

        /// <summary>
        /// Details of the scheduled fee. Present when <c>type</c> is <c>scheduled_fee</c>.
        /// </summary>
        [JsonProperty("scheduled_fee")]
        [STJS.JsonPropertyName("scheduled_fee")]
        public ContractTermScheduledFee ScheduledFee { get; set; }

        /// <summary>
        /// Present when <c>type</c> is <c>time_commitment</c>.
        /// </summary>
        [JsonProperty("time_commitment")]
        [STJS.JsonPropertyName("time_commitment")]
        public ContractTermTimeCommitment TimeCommitment { get; set; }

        /// <summary>
        /// The kind of term. The attribute with the same name as the type holds the term's details.
        /// For example, if <c>type</c> is <c>recurring_price</c>, then <c>recurring_price</c> holds
        /// the details of the term.
        /// One of: <c>pricing_override</c>, <c>recurring_price</c>, <c>scheduled_fee</c>, or
        /// <c>time_commitment</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
