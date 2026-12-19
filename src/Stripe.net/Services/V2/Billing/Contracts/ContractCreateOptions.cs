// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractCreateOptions : BaseOptions, IHasMetadata
    {
        /// <summary>
        /// The reference time that sets the billing times of the contract's recurring prices. For
        /// example, use <c>{type: "config", config: {day_of_month: 1}}</c> to bill on the first day
        /// of each month. If you omit it, each recurring price term bills from its own start time.
        /// The anchor applies to all <c>recurring_price</c> terms of the contract.
        /// </summary>
        [JsonProperty("billing_cycle_anchor")]
        [STJS.JsonPropertyName("billing_cycle_anchor")]
        public ContractCreateBillingCycleAnchorOptions BillingCycleAnchor { get; set; }

        /// <summary>
        /// Customize how Stripe calculates and collects the contract's invoices. All settings are
        /// optional. If you omit <c>collection_method</c>, Stripe charges the customer's payment
        /// method automatically (<c>charge_automatically</c>). Settings that you omit fall back to
        /// the defaults of the customer and your account, where they apply. If you omit <c>tax</c>,
        /// Stripe doesn't calculate tax (<c>off</c>).
        /// </summary>
        [JsonProperty("billing_settings")]
        [STJS.JsonPropertyName("billing_settings")]
        public ContractCreateBillingSettingsOptions BillingSettings { get; set; }

        /// <summary>
        /// Your own reference number for the contract, for example <c>C-2026-0001</c>. It must be
        /// unique among your <c>draft</c> and <c>active</c> contracts. When a contract ends or is
        /// canceled, you can use its number again. Maximum length of 200 characters.
        /// </summary>
        [JsonProperty("contract_number")]
        [STJS.JsonPropertyName("contract_number")]
        public string ContractNumber { get; set; }

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase, for example <c>usd</c>. All prices on the contract must support
        /// this currency. You can't change it later.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The contract's customer ID, for example <c>cus_123</c>.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// Extra data to add to the response. The response doesn't contain the contract's terms or
        /// billing settings unless you include them. For example, pass <c>include: ["terms"]</c> to
        /// get the terms.
        /// One of: <c>billing_settings</c>, or <c>terms</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("include")]
        [STJS.JsonPropertyName("include")]
        public List<string> Include { get; set; }

        /// <summary>
        /// Set of <a href="https://stripe.com/docs/api/metadata">key-value pairs</a> that you can
        /// attach to an object.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The terms of the agreement. Each term is one part of the deal. For example, to bill 50
        /// seats at a monthly price for one year with 20% off the first three months, send two
        /// terms: a <c>recurring_price</c> term with a <c>quantity</c> of <c>"50"</c> that ends one
        /// year after it starts, and a <c>pricing_override</c> term of type <c>multiply</c> with a
        /// <c>factor</c> of <c>"0.8"</c> that ends three months after it starts. You can add,
        /// change, and remove terms later with the Update contract endpoint.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public List<ContractCreateTermOptions> Terms { get; set; }
    }
}
