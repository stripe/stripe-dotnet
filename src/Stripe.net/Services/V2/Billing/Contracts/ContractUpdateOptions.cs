// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractUpdateOptions : BaseOptions, IHasMetadata
    {
        private Dictionary<string, string> metadata;

        /// <summary>
        /// Changes to the contract's terms. Stripe applies all actions together: if one action
        /// fails, Stripe applies none of them. For example, to add 10 seats and end a pricing
        /// override term early in one request, send two <c>update_term</c> actions: one that sets
        /// the seat term's <c>recurring_price.quantity</c> to the new total, and one that sets the
        /// pricing override term's <c>pricing_override.ends_at</c> to <c>{type: "now"}</c>.
        /// </summary>
        [JsonProperty("actions")]
        [STJS.JsonPropertyName("actions")]
        public List<ContractUpdateActionOptions> Actions { get; set; }

        /// <summary>
        /// Changes to how Stripe calculates and collects the contract's invoices. Omitted settings
        /// stay unchanged.
        /// </summary>
        [JsonProperty("billing_settings")]
        [STJS.JsonPropertyName("billing_settings")]
        public ContractUpdateBillingSettingsOptions BillingSettings { get; set; }

        /// <summary>
        /// Update scheduled cancellation. Applies before term actions.
        /// </summary>
        [JsonProperty("cancellation")]
        [STJS.JsonPropertyName("cancellation")]
        public ContractUpdateCancellationOptions Cancellation { get; set; }

        /// <summary>
        /// Your own reference number for the contract, for example <c>C-2026-0001</c>. You can
        /// change it only while the contract is a <c>draft</c>. It must be unique among your
        /// <c>draft</c> and <c>active</c> contracts. Maximum length of 200 characters.
        /// </summary>
        [JsonProperty("contract_number")]
        [STJS.JsonPropertyName("contract_number")]
        public string ContractNumber { get; set; }

        /// <summary>
        /// Extra data to add to the response. The response doesn't contain the contract's terms or
        /// billing settings unless you include them. For example, pass <c>include: ["terms"]</c> to
        /// get the terms.
        /// One of: <c>billing_settings</c>, or <c>terms</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("include")]
        [STJS.JsonPropertyName("include")]
        public List<string> Include { get; set; }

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
    }
}
