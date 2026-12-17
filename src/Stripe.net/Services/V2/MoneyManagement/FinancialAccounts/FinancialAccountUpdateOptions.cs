// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class FinancialAccountUpdateOptions : BaseOptions, IHasMetadata
    {
        private Dictionary<string, string> metadata;

        /// <summary>
        /// A descriptive name for the FinancialAccount, up to 50 characters long. This name appears
        /// in the Stripe Dashboard and embedded components.
        /// </summary>
        [JsonProperty("display_name")]
        [STJS.JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// Sparse flow setting updates. Omitting a field leaves its current value unchanged.
        /// </summary>
        [JsonProperty("flow_settings")]
        [STJS.JsonPropertyName("flow_settings")]
        public FinancialAccountUpdateFlowSettingsOptions FlowSettings { get; set; }

        /// <summary>
        /// Forwarding settings to update after the FinancialAccount is closed. Settings omitted
        /// from the request retain their current values.
        /// </summary>
        [JsonProperty("forwarding_settings")]
        [STJS.JsonPropertyName("forwarding_settings")]
        public FinancialAccountUpdateForwardingSettingsOptions ForwardingSettings { get; set; }

        /// <summary>
        /// Set of key-value pairs that you can attach to the FinancialAccount. Individual keys can
        /// be unset by posting null to them.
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
        /// Parameters for updating storage-specific fields on the FinancialAccount.
        /// </summary>
        [JsonProperty("storage")]
        [STJS.JsonPropertyName("storage")]
        public FinancialAccountUpdateStorageOptions Storage { get; set; }
    }
}
