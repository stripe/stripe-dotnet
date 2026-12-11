// File generated from our OpenAPI spec
namespace Stripe.Climate
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class OrderCreateOptions : BaseOptions, IHasMetadata
    {
        /// <summary>
        /// Requested amount of carbon removal to purchase, in the order currency's smallest unit
        /// (for example, 1000 for 10.00 USD), including fees. Stripe orders the largest quantity
        /// that fits within this amount, so the order's total can differ from it slightly because
        /// of currency rounding. Either this or <c>metric_tons</c> must be specified.
        /// </summary>
        [JsonProperty("amount")]
        [STJS.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// Publicly sharable reference for the end beneficiary of carbon removal. Assumed to be the
        /// Stripe account if not set.
        /// </summary>
        [JsonProperty("beneficiary")]
        [STJS.JsonPropertyName("beneficiary")]
        public OrderBeneficiaryOptions Beneficiary { get; set; }

        /// <summary>
        /// Request currency for the order as a three-letter <a
        /// href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency code</a>, in
        /// lowercase. Must be a supported <a href="https://stripe.com/docs/currencies">settlement
        /// currency for your account</a>. If omitted, the account's default currency will be used.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// Set of <a href="https://docs.stripe.com/api/metadata">key-value pairs</a> that you can
        /// attach to an object. This can be useful for storing additional information about the
        /// object in a structured format. Individual keys can be unset by posting an empty value to
        /// them. All keys can be unset by posting an empty value to <c>metadata</c>.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// Requested number of tons for the order. Either this or <c>amount</c> must be specified.
        /// </summary>
        [JsonProperty("metric_tons")]
        [JsonConverter(typeof(DecimalStringConverter))]
        [STJS.JsonNumberHandling(STJS.JsonNumberHandling.AllowReadingFromString | STJS.JsonNumberHandling.WriteAsString)]
        [STJS.JsonPropertyName("metric_tons")]
        public decimal? MetricTons { get; set; }

        /// <summary>
        /// Unique identifier of the Climate product.
        /// </summary>
        [JsonProperty("product")]
        [STJS.JsonPropertyName("product")]
        public string Product { get; set; }
    }
}
