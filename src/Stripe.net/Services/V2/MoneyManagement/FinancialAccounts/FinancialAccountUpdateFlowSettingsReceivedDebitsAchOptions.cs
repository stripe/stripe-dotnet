// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class FinancialAccountUpdateFlowSettingsReceivedDebitsAchOptions : INestedOptions
    {
        /// <summary>
        /// Whether ACH received debits are enabled. Omit to preserve the current setting, which
        /// defaults to true.
        /// </summary>
        [JsonProperty("enabled")]
        [STJS.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Whether ACH debits need a matching active SpendingMandate. If <c>required</c>, every
        /// non-micro deposit ACH debit without an active SpendingMandate is rejected. If
        /// <c>optional</c>, ACH debits are allowed with or without one.
        /// One of: <c>optional</c>, or <c>required</c>.
        /// </summary>
        [JsonProperty("mandate_behavior")]
        [STJS.JsonPropertyName("mandate_behavior")]
        public string MandateBehavior { get; set; }

        /// <summary>
        /// Account-level per-debit limit. Set to null to clear the limit.
        /// </summary>
        [JsonProperty("transaction_limit")]
        [STJS.JsonPropertyName("transaction_limit")]
        public V2.Amount TransactionLimit { get; set; }
    }
}
