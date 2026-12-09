// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Location specific customer tax exemptions.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CustomerTaxExemption : StripeEntity<CustomerTaxExemption>, IHasId, IHasObject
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

        [JsonProperty("ca")]
        [STJS.JsonPropertyName("ca")]
        public CustomerTaxExemptionCa Ca { get; set; }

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
        /// How was the exemption created.
        /// One of: <c>automatic_customer_liability_shift</c>, or <c>manual</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("creation_source")]
        [STJS.JsonPropertyName("creation_source")]
        public string CreationSource { get; set; }

        /// <summary>
        /// ID of the customer this tax exemption belongs to.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// Present and true when the exemption has been deleted.
        /// </summary>
        [JsonProperty("deleted", NullValueHandling = NullValueHandling.Ignore)]
        [STJS.JsonPropertyName("deleted")]
        public bool Deleted { get; set; }

        /// <summary>
        /// ISO 8601 date (YYYY-MM-DD) when the exemption becomes effective.
        /// </summary>
        [JsonProperty("effective_date")]
        [STJS.JsonPropertyName("effective_date")]
        public string EffectiveDate { get; set; }

        [JsonProperty("es")]
        [STJS.JsonPropertyName("es")]
        public CustomerTaxExemptionEs Es { get; set; }

        /// <summary>
        /// ISO 8601 date (YYYY-MM-DD) when the exemption expires.
        /// </summary>
        [JsonProperty("expiration_date")]
        [STJS.JsonPropertyName("expiration_date")]
        public string ExpirationDate { get; set; }

        /// <summary>
        /// If the object exists in live mode, the value is <c>true</c>. Otherwise, the value is
        /// <c>false</c>, including for objects in a sandbox.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// The reason the customer is exempt.
        /// One of: <c>direct_pay_permit</c>, <c>legacy_contract</c>, or <c>other</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// Additional details about the exemption reason.
        /// </summary>
        [JsonProperty("reason_details")]
        [STJS.JsonPropertyName("reason_details")]
        public CustomerTaxExemptionReasonDetails ReasonDetails { get; set; }

        [JsonProperty("us")]
        [STJS.JsonPropertyName("us")]
        public CustomerTaxExemptionUs Us { get; set; }
    }
}
