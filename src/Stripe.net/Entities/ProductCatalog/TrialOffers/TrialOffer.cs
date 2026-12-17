// File generated from our OpenAPI spec
namespace Stripe.ProductCatalog
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Trial offers let you define free or paid introductory pricing for a subscription item. A
    /// TrialOffer specifies the price to charge during the trial, how many billing intervals
    /// the trial lasts, and what price the subscription item transitions to when the trial
    /// ends. You attach a TrialOffer to a subscription item using
    /// <c>items[current_trial][trial_offer]</c> when creating or updating a subscription.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class TrialOffer : StripeEntity<TrialOffer>, IHasId, IHasObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// Whether the trial offer is active. Set to false to archive the trial offer.
        /// </summary>
        [JsonProperty("active")]
        [STJS.JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonProperty("duration")]
        [STJS.JsonPropertyName("duration")]
        public TrialOfferDuration Duration { get; set; }

        [JsonProperty("end_behavior")]
        [STJS.JsonPropertyName("end_behavior")]
        public TrialOfferEndBehavior EndBehavior { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// A brief description of the trial offer, hidden from customers.
        /// </summary>
        [JsonProperty("nickname")]
        [STJS.JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        #region Expandable Price

        /// <summary>
        /// (ID of the Price)
        /// The price during the trial offer.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string PriceId
        {
            get => this.InternalPrice?.Id;
            set => this.InternalPrice = SetExpandableFieldId(value, this.InternalPrice);
        }

        /// <summary>
        /// (Expanded)
        /// The price during the trial offer.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Price Price
        {
            get => this.InternalPrice?.ExpandedObject;
            set => this.InternalPrice = SetExpandableFieldObject(value, this.InternalPrice);
        }

        [JsonProperty("price")]
        [JsonConverter(typeof(ExpandableFieldConverter<Price>))]
        [STJS.JsonPropertyName("price")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Price>))]
        internal ExpandableField<Price> InternalPrice { get; set; }
        #endregion
    }
}
