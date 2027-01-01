// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateActionUpdateTermOptions : INestedOptions, IHasMetadata, IHasSetTracking
    {
        private Dictionary<string, string> metadata;

        [JsonIgnore]
        [STJS.JsonIgnore]
        internal SetTracker SetTracker { get; } = new SetTracker();

        /// <summary>
        /// Set of <a href="https://stripe.com/docs/api/metadata">key-value pairs</a> that you can
        /// attach to an object. To remove a key, set its value to <c>null</c>. Omitted keys stay
        /// unchanged.
        /// </summary>
        [JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("metadata")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        [STJS.JsonConverter(typeof(STJNullPreservingDictionaryConverter))]
        public Dictionary<string, string> Metadata
        {
            get => this.metadata;
            set
            {
                this.metadata = value;
                this.SetTracker.Track();
            }
        }

        /// <summary>
        /// Changes to a <c>pricing_override</c> term. You can change only its dates. To change the
        /// price, criteria, or priority of an override that hasn't started, remove it and add a new
        /// one. For an override that has started, set its <c>ends_at</c> to <c>{type: "now"}</c>
        /// and add a new override.
        /// </summary>
        [JsonProperty("pricing_override")]
        [STJS.JsonPropertyName("pricing_override")]
        public ContractUpdateActionUpdateTermPricingOverrideOptions PricingOverride { get; set; }

        /// <summary>
        /// Changes to a <c>recurring_price</c> term.
        /// </summary>
        [JsonProperty("recurring_price")]
        [STJS.JsonPropertyName("recurring_price")]
        public ContractUpdateActionUpdateTermRecurringPriceOptions RecurringPrice { get; set; }

        /// <summary>
        /// Changes to a <c>scheduled_fee</c> term.
        /// </summary>
        [JsonProperty("scheduled_fee")]
        [STJS.JsonPropertyName("scheduled_fee")]
        public ContractUpdateActionUpdateTermScheduledFeeOptions ScheduledFee { get; set; }

        /// <summary>
        /// The term to update, by ID or <c>lookup_key</c>.
        /// </summary>
        [JsonProperty("term")]
        [STJS.JsonPropertyName("term")]
        public ContractUpdateActionUpdateTermTermOptions Term { get; set; }

        /// <summary>
        /// Must match the existing term's type. The time commitment type is immutable.
        /// </summary>
        [JsonProperty("time_commitment")]
        [STJS.JsonPropertyName("time_commitment")]
        public ContractUpdateActionUpdateTermTimeCommitmentOptions TimeCommitment { get; set; }

        bool IHasSetTracking.IsPropertySet(string propertyName)
        {
            return this.SetTracker.IsSet(propertyName);
        }
    }
}
