// File generated from our OpenAPI spec
namespace Stripe.Tax
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Tax forms are legal documents which are delivered to one or more tax authorities for
    /// information reporting purposes.
    ///
    /// Related guide: <a href="https://stripe.com/docs/connect/tax-reporting">US tax reporting
    /// for Connect platforms</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Form : StripeEntity<Form>, IHasId, IHasObject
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

        [JsonProperty("au_serr")]
        [STJS.JsonPropertyName("au_serr")]
        public FormAuSerr AuSerr { get; set; }

        [JsonProperty("ca_mrdp")]
        [STJS.JsonPropertyName("ca_mrdp")]
        public FormCaMrdp CaMrdp { get; set; }

        #region Expandable CorrectedBy

        /// <summary>
        /// (ID of the Form)
        /// The form that corrects this form, if any.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CorrectedById
        {
            get => this.InternalCorrectedBy?.Id;
            set => this.InternalCorrectedBy = SetExpandableFieldId(value, this.InternalCorrectedBy);
        }

        /// <summary>
        /// (Expanded)
        /// The form that corrects this form, if any.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Form CorrectedBy
        {
            get => this.InternalCorrectedBy?.ExpandedObject;
            set => this.InternalCorrectedBy = SetExpandableFieldObject(value, this.InternalCorrectedBy);
        }

        [JsonProperty("corrected_by")]
        [JsonConverter(typeof(ExpandableFieldConverter<Form>))]
        [STJS.JsonPropertyName("corrected_by")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Form>))]
        internal ExpandableField<Form> InternalCorrectedBy { get; set; }
        #endregion

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        [JsonProperty("eu_dac7")]
        [STJS.JsonPropertyName("eu_dac7")]
        public FormEuDac7 EuDac7 { get; set; }

        /// <summary>
        /// A list of tax filing statuses. Note that a filing status will only be included if the
        /// form has been filed directly with the jurisdiction’s tax authority.
        /// </summary>
        [JsonProperty("filing_statuses")]
        [STJS.JsonPropertyName("filing_statuses")]
        public List<FormFilingStatus> FilingStatuses { get; set; }

        [JsonProperty("gb_mrdp")]
        [STJS.JsonPropertyName("gb_mrdp")]
        public FormGbMrdp GbMrdp { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        [JsonProperty("nz_mrdp")]
        [STJS.JsonPropertyName("nz_mrdp")]
        public FormNzMrdp NzMrdp { get; set; }

        [JsonProperty("payee")]
        [STJS.JsonPropertyName("payee")]
        public FormPayee Payee { get; set; }

        /// <summary>
        /// Whether the tax form is a mutable draft or a finalized form.
        /// One of: <c>draft</c>, or <c>finalized</c>.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// The type of the tax form. An additional hash is included on the tax form with a name
        /// matching this value. It contains additional information specific to the tax form type.
        /// One of: <c>au_serr</c>, <c>ca_mrdp</c>, <c>eu_dac7</c>, <c>gb_mrdp</c>, <c>nz_mrdp</c>,
        /// <c>us_1099_k</c>, <c>us_1099_misc</c>, or <c>us_1099_nec</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonProperty("us_1099_k")]
        [STJS.JsonPropertyName("us_1099_k")]
        public FormUs1099K Us1099K { get; set; }

        [JsonProperty("us_1099_misc")]
        [STJS.JsonPropertyName("us_1099_misc")]
        public FormUs1099Misc Us1099Misc { get; set; }

        [JsonProperty("us_1099_nec")]
        [STJS.JsonPropertyName("us_1099_nec")]
        public FormUs1099Nec Us1099Nec { get; set; }
    }
}
