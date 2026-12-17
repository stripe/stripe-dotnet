// File generated from our OpenAPI spec
namespace Stripe.Radar
{
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class PaymentEvaluationRules : StripeEntity<PaymentEvaluationRules>
    {
        /// <summary>
        /// Data to report on the Payment Record before the rules in <c>pending</c> can be
        /// evaluated. Not present when there is nothing to report.
        /// </summary>
        [JsonProperty("dependencies")]
        [STJS.JsonPropertyName("dependencies")]
        public PaymentEvaluationRulesDependencies Dependencies { get; set; }

        #region Expandable Matched

        /// <summary>
        /// (IDs of the Matched)
        /// List of Radar rule tokens that matched during evaluation. Expandable to full rule
        /// objects.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<string> MatchedIds
        {
            get => this.InternalMatched?.Select((x) => x.Id).ToList();
            set => this.InternalMatched = SetExpandableArrayIds<Rule>(value);
        }

        /// <summary>
        /// (Expanded)
        /// List of Radar rule tokens that matched during evaluation. Expandable to full rule
        /// objects.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<Rule> Matched
        {
            get => this.InternalMatched?.Select((x) => x.ExpandedObject).ToList();
            set => this.InternalMatched = SetExpandableArrayObjects(value);
        }

        [JsonProperty("matched", ItemConverterType = typeof(ExpandableFieldConverter<Rule>))]
        [STJS.JsonPropertyName("matched")]
        internal List<ExpandableField<Rule>> InternalMatched { get; set; }
        #endregion

        #region Expandable Pending

        /// <summary>
        /// (IDs of the Pending)
        /// List of Radar rule tokens that can't be evaluated until the data in <c>dependencies</c>
        /// is reported. Expandable to full rule objects.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<string> PendingIds
        {
            get => this.InternalPending?.Select((x) => x.Id).ToList();
            set => this.InternalPending = SetExpandableArrayIds<Rule>(value);
        }

        /// <summary>
        /// (Expanded)
        /// List of Radar rule tokens that can't be evaluated until the data in <c>dependencies</c>
        /// is reported. Expandable to full rule objects.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public List<Rule> Pending
        {
            get => this.InternalPending?.Select((x) => x.ExpandedObject).ToList();
            set => this.InternalPending = SetExpandableArrayObjects(value);
        }

        [JsonProperty("pending", ItemConverterType = typeof(ExpandableFieldConverter<Rule>))]
        [STJS.JsonPropertyName("pending")]
        internal List<ExpandableField<Rule>> InternalPending { get; set; }
        #endregion

        #region Expandable Selected

        /// <summary>
        /// (ID of the Rule)
        /// The Radar rule token selected as the decisive rule for this evaluation. Expandable to
        /// the full rule object.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string SelectedId
        {
            get => this.InternalSelected?.Id;
            set => this.InternalSelected = SetExpandableFieldId(value, this.InternalSelected);
        }

        /// <summary>
        /// (Expanded)
        /// The Radar rule token selected as the decisive rule for this evaluation. Expandable to
        /// the full rule object.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Rule Selected
        {
            get => this.InternalSelected?.ExpandedObject;
            set => this.InternalSelected = SetExpandableFieldObject(value, this.InternalSelected);
        }

        [JsonProperty("selected")]
        [JsonConverter(typeof(ExpandableFieldConverter<Rule>))]
        [STJS.JsonPropertyName("selected")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Rule>))]
        internal ExpandableField<Rule> InternalSelected { get; set; }
        #endregion

        /// <summary>
        /// Whether rule evaluation is final. If <c>requires_dependencies</c>, report the data
        /// listed in <c>dependencies</c> on the Payment Record, then evaluate the Payment Record
        /// again.
        /// One of: <c>complete</c>, or <c>requires_dependencies</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
