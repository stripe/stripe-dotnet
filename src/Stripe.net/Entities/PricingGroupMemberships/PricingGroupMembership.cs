// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A connected account's effective pricing groups.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PricingGroupMembership : StripeEntity<PricingGroupMembership>, IHasObject
    {
        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        #region Expandable InstantPayoutsPricingGroup

        /// <summary>
        /// (ID of the PricingGroup)
        /// Effective instant payouts pricing group. Null for custom pricing or when no default
        /// group exists.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string InstantPayoutsPricingGroupId
        {
            get => this.InternalInstantPayoutsPricingGroup?.Id;
            set => this.InternalInstantPayoutsPricingGroup = SetExpandableFieldId(value, this.InternalInstantPayoutsPricingGroup);
        }

        /// <summary>
        /// (Expanded)
        /// Effective instant payouts pricing group. Null for custom pricing or when no default
        /// group exists.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PricingGroup InstantPayoutsPricingGroup
        {
            get => this.InternalInstantPayoutsPricingGroup?.ExpandedObject;
            set => this.InternalInstantPayoutsPricingGroup = SetExpandableFieldObject(value, this.InternalInstantPayoutsPricingGroup);
        }

        [JsonProperty("instant_payouts_pricing_group")]
        [JsonConverter(typeof(ExpandableFieldConverter<PricingGroup>))]
        [STJS.JsonPropertyName("instant_payouts_pricing_group")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PricingGroup>))]
        internal ExpandableField<PricingGroup> InternalInstantPayoutsPricingGroup { get; set; }
        #endregion

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        #region Expandable PaymentsPricingGroup

        /// <summary>
        /// (ID of the PricingGroup)
        /// Effective payments pricing group. Null for custom pricing or when no default group
        /// exists.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PaymentsPricingGroupId
        {
            get => this.InternalPaymentsPricingGroup?.Id;
            set => this.InternalPaymentsPricingGroup = SetExpandableFieldId(value, this.InternalPaymentsPricingGroup);
        }

        /// <summary>
        /// (Expanded)
        /// Effective payments pricing group. Null for custom pricing or when no default group
        /// exists.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public PricingGroup PaymentsPricingGroup
        {
            get => this.InternalPaymentsPricingGroup?.ExpandedObject;
            set => this.InternalPaymentsPricingGroup = SetExpandableFieldObject(value, this.InternalPaymentsPricingGroup);
        }

        [JsonProperty("payments_pricing_group")]
        [JsonConverter(typeof(ExpandableFieldConverter<PricingGroup>))]
        [STJS.JsonPropertyName("payments_pricing_group")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<PricingGroup>))]
        internal ExpandableField<PricingGroup> InternalPaymentsPricingGroup { get; set; }
        #endregion
    }
}
