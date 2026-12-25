// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// A contract is a sales agreement between you and a customer. It records what the customer
    /// buys, the price they agreed to pay, and how long the agreement lasts. You describe the
    /// agreement with terms. Each term is one part of the deal. For example, a recurring price
    /// term can bill 50 seats at $20 per seat each month, a scheduled fee term can bill a
    /// $5,000 setup fee in two payments, and a pricing override term can give 20% off the seats
    /// for the first three months. A contract starts in <c>draft</c> status, where you can
    /// review and change it without billing the customer. When you activate it, the status
    /// changes to <c>active</c> and billing starts. The contract becomes <c>ended</c> when
    /// nothing is left to bill, or <c>canceled</c> if you cancel it first.
    /// </summary>
    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class Contract : StripeEntity<Contract>, IHasId, IHasMetadata, IHasObject
    {
        /// <summary>
        /// Unique identifier for the contract, for example <c>cntrct_123</c>.
        /// </summary>
        [JsonProperty("id")]
        [STJS.JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// String representing the object's type. Objects of the same type share the same value of
        /// the object field.
        /// </summary>
        [JsonProperty("object")]
        [STJS.JsonPropertyName("object")]
        public string Object { get; set; }

        /// <summary>
        /// The reference time that sets the billing times of the contract's recurring prices. For
        /// example, a monthly price with an anchor on the 15th bills on the 15th of each month. If
        /// this is empty, each recurring price term anchors to its own start time.
        /// </summary>
        [JsonProperty("billing_cycle_anchor")]
        [STJS.JsonPropertyName("billing_cycle_anchor")]
        public ContractBillingCycleAnchor BillingCycleAnchor { get; set; }

        /// <summary>
        /// How Stripe creates and collects the contract's invoices, such as the payment method and
        /// the tax settings.
        /// </summary>
        [JsonProperty("billing_settings")]
        [STJS.JsonPropertyName("billing_settings")]
        public ContractBillingSettings BillingSettings { get; set; }

        /// <summary>
        /// Details around the contract's cancellation, if applicable.
        /// </summary>
        [JsonProperty("cancellation")]
        [STJS.JsonPropertyName("cancellation")]
        public ContractCancellation Cancellation { get; set; }

        /// <summary>
        /// Whether the customer is up to date with payments for the contract's invoices.
        /// One of: <c>blocked</c>, <c>current</c>, <c>past_due</c>, or <c>unpaid</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("collection_status")]
        [STJS.JsonPropertyName("collection_status")]
        public string CollectionStatus { get; set; }

        /// <summary>
        /// The times at which <c>collection_status</c> last changed to each value.
        /// </summary>
        [JsonProperty("collection_status_transitions")]
        [STJS.JsonPropertyName("collection_status_transitions")]
        public ContractCollectionStatusTransitions CollectionStatusTransitions { get; set; }

        /// <summary>
        /// Your own reference number for the contract, for example <c>C-2026-0001</c>. It's unique
        /// among your <c>draft</c> and <c>active</c> contracts.
        /// </summary>
        [JsonProperty("contract_number")]
        [STJS.JsonPropertyName("contract_number")]
        public string ContractNumber { get; set; }

        /// <summary>
        /// Time at which the contract was created.
        /// </summary>
        [JsonProperty("created")]
        [STJS.JsonPropertyName("created")]
        public DateTime Created { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Three-letter <a href="https://www.iso.org/iso-4217-currency-codes.html">ISO currency
        /// code</a>, in lowercase, for example <c>usd</c>. All prices and amounts on the contract
        /// use this currency.
        /// </summary>
        [JsonProperty("currency")]
        [STJS.JsonPropertyName("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// The ID of the contract's customer, for example <c>cus_123</c>.
        /// </summary>
        [JsonProperty("customer")]
        [STJS.JsonPropertyName("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// Has the value <c>true</c> if the object exists in live mode or the value <c>false</c> if
        /// the object exists in test mode.
        /// </summary>
        [JsonProperty("livemode")]
        [STJS.JsonPropertyName("livemode")]
        public bool Livemode { get; set; }

        /// <summary>
        /// Set of <a href="https://stripe.com/docs/api/metadata">key-value pairs</a> that you can
        /// attach to an object.
        /// </summary>
        [JsonProperty("metadata")]
        [STJS.JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The lifecycle status of the contract: <c>draft</c>, <c>active</c>, <c>ended</c>, or
        /// <c>canceled</c>. Stripe bills the customer only while the contract is <c>active</c>.
        /// One of: <c>active</c>, <c>canceled</c>, <c>draft</c>, or <c>ended</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// The times at which the contract changed status, for example when it was activated.
        /// </summary>
        [JsonProperty("status_transitions")]
        [STJS.JsonPropertyName("status_transitions")]
        public ContractStatusTransitions StatusTransitions { get; set; }

        /// <summary>
        /// The terms of the contract. Each term is one part of the agreement, such as a recurring
        /// price or a pricing override. Present only when you include <c>terms</c> in the
        /// <c>include</c> parameter. If the contract has more terms than the response contains, use
        /// the List contract terms endpoint to get all terms.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public V2.StripeList<ContractTerm> Terms { get; set; }

        /// <summary>
        /// The test clock this contract's customer is attached to, if any.
        /// </summary>
        [JsonProperty("test_clock")]
        [STJS.JsonPropertyName("test_clock")]
        public string TestClock { get; set; }
    }
}
