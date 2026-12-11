// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionAddTermOptions : INestedOptions, IHasMetadata
    {
        /// <summary>
        /// Your own unique name for the term, for example <c>platform_fee</c>. It must be unique
        /// among all terms on the contract. You can use it instead of the term ID to refer to the
        /// term in later requests, such as in an <c>update_term</c> action or in pricing override
        /// <c>criteria</c>. You can't change it after you create the term.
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
        /// Details of the pricing override. Required when <c>type</c> is <c>pricing_override</c>.
        /// </summary>
        [JsonProperty("pricing_override")]
        [STJS.JsonPropertyName("pricing_override")]
        public ContractUpdateActionAddTermPricingOverrideOptions PricingOverride { get; set; }

        /// <summary>
        /// Details of the recurring price. Required when <c>type</c> is <c>recurring_price</c>.
        /// </summary>
        [JsonProperty("recurring_price")]
        [STJS.JsonPropertyName("recurring_price")]
        public ContractUpdateActionAddTermRecurringPriceOptions RecurringPrice { get; set; }

        /// <summary>
        /// Details of the scheduled fee. Required when <c>type</c> is <c>scheduled_fee</c>.
        /// </summary>
        [JsonProperty("scheduled_fee")]
        [STJS.JsonPropertyName("scheduled_fee")]
        public ContractUpdateActionAddTermScheduledFeeOptions ScheduledFee { get; set; }

        /// <summary>
        /// Required when <c>type</c> is <c>time_commitment</c>.
        /// </summary>
        [JsonProperty("time_commitment")]
        [STJS.JsonPropertyName("time_commitment")]
        public ContractUpdateActionAddTermTimeCommitmentOptions TimeCommitment { get; set; }

        /// <summary>
        /// The kind of term. You must also send the attribute with the same name. For example, if
        /// <c>type</c> is <c>scheduled_fee</c>, send <c>scheduled_fee</c>. You can't change it
        /// after you create the term.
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
