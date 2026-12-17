// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// You can add one or multiple tax IDs to a <a
    /// href="https://docs.stripe.com/api/customers">customer</a> or account. Customer and
    /// account tax IDs get displayed on related invoices and credit notes.
    ///
    /// Related guides: <a href="https://docs.stripe.com/billing/taxes/tax-ids">Customer tax
    /// identification numbers</a>, <a
    /// href="https://docs.stripe.com/invoicing/connect#account-tax-ids">Account tax IDs</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class TaxId : StripeEntity<TaxId>, IHasId, IHasObject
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
        /// Two-letter ISO code representing the country of the tax ID.
        /// </summary>
        [JsonProperty("country")]
        [STJS.JsonPropertyName("country")]
        public string Country { get; set; }

        /// <summary>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        #region Expandable Customer

        /// <summary>
        /// (ID of the Customer)
        /// ID of the customer.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public string CustomerId
        {
            get => this.InternalCustomer?.Id;
            set => this.InternalCustomer = SetExpandableFieldId(value, this.InternalCustomer);
        }

        /// <summary>
        /// (Expanded)
        /// ID of the customer.
        ///
        /// For more information, see the <a href="https://stripe.com/docs/expand">expand documentation</a>.
        /// </summary>
        [JsonIgnore]
        [STJS.JsonIgnore]
        public Customer Customer
        {
            get => this.InternalCustomer?.ExpandedObject;
            set => this.InternalCustomer = SetExpandableFieldObject(value, this.InternalCustomer);
        }

        [JsonProperty("customer")]
        [JsonConverter(typeof(ExpandableFieldConverter<Customer>))]
        [STJS.JsonPropertyName("customer")]
        [STJS.JsonConverter(typeof(STJExpandableFieldConverter<Customer>))]
        internal ExpandableField<Customer> InternalCustomer { get; set; }
        #endregion

        /// <summary>
        /// ID of the Account representing the customer.
        /// </summary>
        [JsonProperty("customer_account")]
        [STJS.JsonPropertyName("customer_account")]
        public string CustomerAccount { get; set; }

        /// <summary>
        /// Whether this object is deleted or not.
        /// </summary>
        [JsonProperty("deleted", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("deleted")]
        [STJS.JsonIgnore(Condition = STJS.JsonIgnoreCondition.WhenWritingNull)]
        public bool? Deleted { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The account or customer the tax ID belongs to.
        /// </summary>
        [JsonProperty("owner")]
        [STJS.JsonPropertyName("owner")]
        public TaxIdOwner Owner { get; set; }

        /// <summary>
        /// Type of the tax ID, one of <c>ad_nrt</c>, <c>ae_trn</c>, <c>al_tin</c>, <c>am_tin</c>,
        /// <c>ao_tin</c>, <c>ar_cuit</c>, <c>au_abn</c>, <c>au_acn</c>, <c>au_arn</c>,
        /// <c>au_wpn</c>, <c>aw_tin</c>, <c>az_tin</c>, <c>ba_tin</c>, <c>bb_tin</c>,
        /// <c>bd_bin</c>, <c>bf_ifu</c>, <c>bg_uic</c>, <c>bh_vat</c>, <c>bj_ifu</c>,
        /// <c>bo_tin</c>, <c>br_cnpj</c>, <c>br_cpf</c>, <c>bs_tin</c>, <c>bw_vat</c>,
        /// <c>by_tin</c>, <c>ca_bn</c>, <c>ca_gst_hst</c>, <c>ca_pst_bc</c>, <c>ca_pst_mb</c>,
        /// <c>ca_pst_sk</c>, <c>ca_qst</c>, <c>cd_nif</c>, <c>ch_uid</c>, <c>ch_vat</c>,
        /// <c>ci_vat</c>, <c>cl_tin</c>, <c>cm_niu</c>, <c>cn_tin</c>, <c>co_nit</c>,
        /// <c>cr_tin</c>, <c>cv_nif</c>, <c>cz_dic</c>, <c>de_stn</c>, <c>do_rcn</c>,
        /// <c>ec_ruc</c>, <c>eg_tin</c>, <c>es_cif</c>, <c>et_tin</c>, <c>eu_oss_vat</c>,
        /// <c>eu_vat</c>, <c>fo_vat</c>, <c>fr_siren</c>, <c>fr_siret</c>, <c>fr_spi</c>,
        /// <c>gb_vat</c>, <c>ge_vat</c>, <c>gh_tin</c>, <c>gi_tin</c>, <c>gn_nif</c>, <c>hk_br</c>,
        /// <c>hr_oib</c>, <c>hu_tin</c>, <c>ic_nif</c>, <c>id_npwp</c>, <c>il_vat</c>,
        /// <c>in_gst</c>, <c>is_kt</c>, <c>is_vat</c>, <c>it_cf</c>, <c>jp_cn</c>, <c>jp_rn</c>,
        /// <c>jp_trn</c>, <c>ke_pin</c>, <c>kg_tin</c>, <c>kh_tin</c>, <c>kr_brn</c>,
        /// <c>kz_bin</c>, <c>la_tin</c>, <c>li_uid</c>, <c>li_vat</c>, <c>lk_vat</c>,
        /// <c>ma_vat</c>, <c>md_cf</c>, <c>md_vat</c>, <c>me_pib</c>, <c>mk_vat</c>, <c>mr_nif</c>,
        /// <c>mu_vat</c>, <c>mx_rfc</c>, <c>my_frp</c>, <c>my_itn</c>, <c>my_sst</c>,
        /// <c>mz_nuit</c>, <c>ng_tin</c>, <c>no_vat</c>, <c>no_voec</c>, <c>np_pan</c>,
        /// <c>nz_bn</c>, <c>nz_gst</c>, <c>om_vat</c>, <c>pe_ruc</c>, <c>ph_tin</c>, <c>pl_nip</c>,
        /// <c>pt_nif</c>, <c>py_ruc</c>, <c>ro_tin</c>, <c>rs_pib</c>, <c>ru_inn</c>,
        /// <c>ru_kpp</c>, <c>sa_vat</c>, <c>sg_gst</c>, <c>sg_uen</c>, <c>si_tin</c>,
        /// <c>sm_coe</c>, <c>sn_ninea</c>, <c>sr_fin</c>, <c>sv_nit</c>, <c>th_vat</c>,
        /// <c>tj_tin</c>, <c>tr_tin</c>, <c>tt_bir</c>, <c>tt_vat</c>, <c>tw_vat</c>,
        /// <c>tz_vat</c>, <c>ua_vat</c>, <c>ug_tin</c>, <c>us_ein</c>, <c>uy_ruc</c>,
        /// <c>uz_tin</c>, <c>uz_vat</c>, <c>ve_rif</c>, <c>vn_tin</c>, <c>za_vat</c>,
        /// <c>zm_tin</c>, or <c>zw_tin</c>. Note that some legacy tax IDs have type <c>unknown</c>.
        /// One of: <c>ad_nrt</c>, <c>ae_trn</c>, <c>al_tin</c>, <c>am_tin</c>, <c>ao_tin</c>,
        /// <c>ar_cuit</c>, <c>au_abn</c>, <c>au_acn</c>, <c>au_arn</c>, <c>au_wpn</c>,
        /// <c>aw_tin</c>, <c>az_tin</c>, <c>ba_tin</c>, <c>bb_tin</c>, <c>bd_bin</c>,
        /// <c>bf_ifu</c>, <c>bg_uic</c>, <c>bh_vat</c>, <c>bj_ifu</c>, <c>bo_tin</c>,
        /// <c>br_cnpj</c>, <c>br_cpf</c>, <c>bs_tin</c>, <c>bw_vat</c>, <c>by_tin</c>,
        /// <c>ca_bn</c>, <c>ca_gst_hst</c>, <c>ca_pst_bc</c>, <c>ca_pst_mb</c>, <c>ca_pst_sk</c>,
        /// <c>ca_qst</c>, <c>cd_nif</c>, <c>ch_uid</c>, <c>ch_vat</c>, <c>ci_vat</c>,
        /// <c>cl_tin</c>, <c>cm_niu</c>, <c>cn_tin</c>, <c>co_nit</c>, <c>cr_tin</c>,
        /// <c>cv_nif</c>, <c>cz_dic</c>, <c>de_stn</c>, <c>do_rcn</c>, <c>ec_ruc</c>,
        /// <c>eg_tin</c>, <c>es_cif</c>, <c>et_tin</c>, <c>eu_oss_vat</c>, <c>eu_vat</c>,
        /// <c>fo_vat</c>, <c>fr_siren</c>, <c>fr_siret</c>, <c>fr_spi</c>, <c>gb_vat</c>,
        /// <c>ge_vat</c>, <c>gh_tin</c>, <c>gi_tin</c>, <c>gn_nif</c>, <c>hk_br</c>, <c>hr_oib</c>,
        /// <c>hu_tin</c>, <c>ic_nif</c>, <c>id_npwp</c>, <c>il_vat</c>, <c>in_gst</c>,
        /// <c>is_kt</c>, <c>is_vat</c>, <c>it_cf</c>, <c>jp_cn</c>, <c>jp_rn</c>, <c>jp_trn</c>,
        /// <c>ke_pin</c>, <c>kg_tin</c>, <c>kh_tin</c>, <c>kr_brn</c>, <c>kz_bin</c>,
        /// <c>la_tin</c>, <c>li_uid</c>, <c>li_vat</c>, <c>lk_vat</c>, <c>ma_vat</c>, <c>md_cf</c>,
        /// <c>md_vat</c>, <c>me_pib</c>, <c>mk_vat</c>, <c>mr_nif</c>, <c>mu_vat</c>,
        /// <c>mx_rfc</c>, <c>my_frp</c>, <c>my_itn</c>, <c>my_sst</c>, <c>mz_nuit</c>,
        /// <c>ng_tin</c>, <c>no_vat</c>, <c>no_voec</c>, <c>np_pan</c>, <c>nz_bn</c>,
        /// <c>nz_gst</c>, <c>om_vat</c>, <c>pe_ruc</c>, <c>ph_tin</c>, <c>pl_nip</c>,
        /// <c>pt_nif</c>, <c>py_ruc</c>, <c>ro_tin</c>, <c>rs_pib</c>, <c>ru_inn</c>,
        /// <c>ru_kpp</c>, <c>sa_vat</c>, <c>sg_gst</c>, <c>sg_uen</c>, <c>si_tin</c>,
        /// <c>sm_coe</c>, <c>sn_ninea</c>, <c>sr_fin</c>, <c>sv_nit</c>, <c>th_vat</c>,
        /// <c>tj_tin</c>, <c>tr_tin</c>, <c>tt_bir</c>, <c>tt_vat</c>, <c>tw_vat</c>,
        /// <c>tz_vat</c>, <c>ua_vat</c>, <c>ug_tin</c>, <c>unknown</c>, <c>us_ein</c>,
        /// <c>uy_ruc</c>, <c>uz_tin</c>, <c>uz_vat</c>, <c>ve_rif</c>, <c>vn_tin</c>,
        /// <c>za_vat</c>, <c>zm_tin</c>, or <c>zw_tin</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Value of the tax ID.
        /// </summary>
        [JsonProperty("value")]
        [STJS.JsonPropertyName("value")]
        public string Value { get; set; }

        /// <summary>
        /// Tax ID verification information.
        /// </summary>
        [JsonProperty("verification")]
        [STJS.JsonPropertyName("verification")]
        public TaxIdVerification Verification { get; set; }
    }
}
