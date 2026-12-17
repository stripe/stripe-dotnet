// File generated from our OpenAPI spec
namespace Stripe.Tax
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A Tax Transaction records the tax collected from or refunded to your customer.
    ///
    /// Related guide: <a
    /// href="https://docs.stripe.com/tax/payment-intent/custom#tax-transaction">Calculate tax
    /// in your custom payment flow</a>.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Transaction : StripeEntity<Transaction>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the transaction.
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
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        /// </summary>
        [JsonProperty("created")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("created")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase. Must be a <a href="https://stripe.com/docs/currencies">supported
        /// currency</a>.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The ID of an existing <a
        /// href="https://docs.stripe.com/api/customers/object">Customer</a> used for the resource.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        [JsonProperty("customer_details")]
        [STJS.JsonPropertyName("customer_details")]
        public TransactionCustomerDetails CustomerDetails { get; set; }

        /// <summary>
        /// The tax collected or refunded, by line item.
        /// </summary>
        [JsonProperty("line_items")]
        [STJS.JsonPropertyName("line_items")]
        public StripeList<TransactionLineItem> LineItems { get; set; }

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
        /// The Unix timestamp representing when the tax liability is assumed or reduced.
        /// </summary>
        [JsonProperty("posted_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("posted_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime PostedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// A custom unique identifier, such as 'myOrder_123'.
        /// </summary>
        [JsonProperty("reference")]
        [STJS.JsonPropertyName("reference")]
        public string Reference { get; set; }

        /// <summary>
        /// If <c>type=reversal</c>, contains information about what was reversed.
        /// </summary>
        [JsonProperty("reversal")]
        [STJS.JsonPropertyName("reversal")]
        public TransactionReversal Reversal { get; set; }

        /// <summary>
        /// The details of the ship from location, such as the address.
        /// </summary>
        [JsonProperty("ship_from_details")]
        [STJS.JsonPropertyName("ship_from_details")]
        public TransactionShipFromDetails ShipFromDetails { get; set; }

        /// <summary>
        /// The shipping cost details for the transaction.
        /// </summary>
        [JsonProperty("shipping_cost")]
        [STJS.JsonPropertyName("shipping_cost")]
        public TransactionShippingCost ShippingCost { get; set; }

        /// <summary>
        /// The calculation uses the tax rules and rates that are in effect at this timestamp,
        /// expressed in seconds since the Unix epoch (January 1, 1970, at 00:00 UTC). Stripe Tax
        /// interprets this timestamp in each taxing jurisdiction's timezone to determine the
        /// applicable rules and rates. You can use a date up to 31 days in the past or up to 31
        /// days in the future. If you use a future date, Stripe doesn't guarantee that the expected
        /// tax rules and rate being used match the actual rules and rate that will be in effect on
        /// that date. We deploy tax changes before their effective date, but not within a fixed
        /// window.
        /// </summary>
        [JsonProperty("tax_date")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("tax_date")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime TaxDate { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// If <c>reversal</c>, this transaction reverses an earlier transaction.
        /// One of: <c>reversal</c>, or <c>transaction</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
