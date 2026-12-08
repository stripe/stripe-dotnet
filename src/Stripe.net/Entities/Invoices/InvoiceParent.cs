// File generated from our OpenAPI spec
namespace Stripe
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class InvoiceParent : StripeEntity<InvoiceParent>
    {
        /// <summary>
        /// Details about the billing group that generated this invoice.
        /// </summary>
        [JsonProperty("billing_group_details")]
        [STJS.JsonPropertyName("billing_group_details")]
        public InvoiceParentBillingGroupDetails BillingGroupDetails { get; set; }

        /// <summary>
        /// Details about the contract that generated this invoice.
        /// </summary>
        [JsonProperty("contract_details")]
        [STJS.JsonPropertyName("contract_details")]
        public InvoiceParentContractDetails ContractDetails { get; set; }

        /// <summary>
        /// Details about the quote that generated this invoice.
        /// </summary>
        [JsonProperty("quote_details")]
        [STJS.JsonPropertyName("quote_details")]
        public InvoiceParentQuoteDetails QuoteDetails { get; set; }

        /// <summary>
        /// Details about the schedule that generated this invoice.
        /// </summary>
        [JsonProperty("schedule_details")]
        [STJS.JsonPropertyName("schedule_details")]
        public InvoiceParentScheduleDetails ScheduleDetails { get; set; }

        /// <summary>
        /// Details about the subscription that generated this invoice.
        /// </summary>
        [JsonProperty("subscription_details")]
        [STJS.JsonPropertyName("subscription_details")]
        public InvoiceParentSubscriptionDetails SubscriptionDetails { get; set; }

        /// <summary>
        /// The type of parent that generated this invoice.
        /// One of: <c>billing_group_details</c>, <c>contract_details</c>, <c>quote_details</c>,
        /// <c>schedule_details</c>, or <c>subscription_details</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
