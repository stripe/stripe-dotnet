// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Tax rates can be applied to <a
    /// href="https://stripe.com/invoicing/taxes/tax-rates">invoices</a>, <a
    /// href="https://stripe.com/billing/taxes/tax-rates">subscriptions</a> and <a
    /// href="https://stripe.com/payments/checkout/use-manual-tax-rates">Checkout Sessions</a>
    /// to collect tax.
    ///
    /// Related guide: <a href="https://stripe.com/billing/taxes/tax-rates">Tax rates</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class TaxRate : StripeEntity<TaxRate>, IHasId, IHasMetadata, IHasObject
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
        /// Defaults to <c>true</c>. When set to <c>false</c>, this tax rate cannot be used with new
        /// applications or Checkout Sessions, but will still work for subscriptions and invoices
        /// that already have it set.
        /// </summary>
        [JsonProperty("active")]
        [STJS.JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// Two-letter country code (<a href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO
        /// 3166-1 alpha-2</a>).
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

        /// <summary>
        /// An arbitrary string attached to the tax rate for your internal use only. It will not be
        /// visible to your customers.
        /// </summary>
        [JsonProperty("description")]
        [STJS.JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// The display name of the tax rates as it will appear to your customer on their receipt
        /// email, PDF, and the hosted invoice page.
        /// </summary>
        [JsonProperty("display_name")]
        [STJS.JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// Actual/effective tax rate percentage out of 100. For tax calculations with
        /// automatic_tax[enabled]=true, this percentage reflects the rate actually used to
        /// calculate tax based on the product's taxability and whether the user is registered to
        /// collect taxes in the corresponding jurisdiction.
        /// </summary>
        [JsonProperty("effective_percentage")]
        [STJS.JsonPropertyName("effective_percentage")]
        public decimal? EffectivePercentage { get; set; }

        /// <summary>
        /// The amount of the tax rate when the <c>rate_type</c> is <c>flat_amount</c>. Tax rates
        /// with <c>rate_type</c> <c>percentage</c> can vary based on the transaction, resulting in
        /// this field being <c>null</c>. This field exposes the amount and currency of the flat tax
        /// rate.
        /// </summary>
        [JsonProperty("flat_amount")]
        [STJS.JsonPropertyName("flat_amount")]
        public TaxRateFlatAmount FlatAmount { get; set; }

        /// <summary>
        /// This specifies if the tax rate is inclusive or exclusive.
        /// </summary>
        [JsonProperty("inclusive")]
        [STJS.JsonPropertyName("inclusive")]
        public bool Inclusive { get; set; }

        /// <summary>
        /// The jurisdiction for the tax rate. You can use this label field for tax reporting
        /// purposes. It also appears on your customer’s invoice.
        /// </summary>
        [JsonProperty("jurisdiction")]
        [STJS.JsonPropertyName("jurisdiction")]
        public string Jurisdiction { get; set; }

        /// <summary>
        /// The level of the jurisdiction that imposes this tax rate. Will be <c>null</c> for
        /// manually defined tax rates.
        /// One of: <c>city</c>, <c>country</c>, <c>county</c>, <c>district</c>, <c>multiple</c>, or
        /// <c>state</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("jurisdiction_level")]
        [STJS.JsonPropertyName("jurisdiction_level")]
        public string JurisdictionLevel { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Tax rate percentage out of 100. For tax calculations with automatic_tax[enabled]=true,
        /// this percentage includes the statutory tax rate of non-taxable jurisdictions.
        /// </summary>
        [JsonProperty("percentage")]
        [STJS.JsonPropertyName("percentage")]
        public decimal Percentage { get; set; }

        /// <summary>
        /// Indicates the type of tax rate applied to the taxable amount. For tax rates created by
        /// Stripe Tax, this value can be <c>null</c> when no tax applies to the location. For all
        /// other tax rates, the value is always <c>percentage</c>.
        /// One of: <c>flat_amount</c>, or <c>percentage</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("rate_type")]
        [STJS.JsonPropertyName("rate_type")]
        public string RateType { get; set; }

        /// <summary>
        /// <a href="https://en.wikipedia.org/wiki/ISO_3166-2">ISO 3166-2 subdivision code</a>,
        /// without country prefix. For example, "NY" for New York, United States.
        /// </summary>
        [JsonProperty("state")]
        [STJS.JsonPropertyName("state")]
        public string State { get; set; }

        /// <summary>
        /// The high-level tax type, such as <c>vat</c> or <c>sales_tax</c>.
        /// One of: <c>admissions_tax</c>, <c>amusement_tax</c>, <c>attendance_tax</c>,
        /// <c>communications_tax</c>, <c>digital_excise_tax</c>, <c>entertainment_tax</c>,
        /// <c>get_fund</c>, <c>gross_receipts_tax</c>, <c>gst</c>, <c>hospitality_tax</c>,
        /// <c>hst</c>, <c>igst</c>, <c>jct</c>, <c>lease_tax</c>, <c>luxury_tax</c>,
        /// <c>mass_transit_parking_tax</c>, <c>nhil</c>, <c>parking_tax</c>, <c>pst</c>,
        /// <c>qst</c>, <c>resort_tax</c>, <c>retail_delivery_fee</c>, <c>rst</c>, <c>sales_tax</c>,
        /// <c>service_tax</c>, <c>tourism_tax</c>, <c>utility_users_tax</c>, or <c>vat</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("tax_type")]
        [STJS.JsonPropertyName("tax_type")]
        public string TaxType { get; set; }
    }
}
