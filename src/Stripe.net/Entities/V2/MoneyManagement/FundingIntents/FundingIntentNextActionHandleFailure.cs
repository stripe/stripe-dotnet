// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class FundingIntentNextActionHandleFailure : StripeEntity<FundingIntentNextActionHandleFailure>
    {
        /// <summary>
        /// The reason the attempt failed.
        /// One of: <c>account_closed</c>, <c>account_frozen_or_blocked</c>,
        /// <c>altered_or_fictitious_item</c>, <c>branch_or_account_sold</c>,
        /// <c>cannot_be_represented</c>, <c>cannot_determine_amount</c>, <c>could_not_process</c>,
        /// <c>duplicate_presentment</c>, <c>endorsement_irregular</c>, <c>endorsement_missing</c>,
        /// <c>forged_and_counterfeit_warranty_breach</c>, <c>forgery</c>,
        /// <c>image_security_check_failed</c>, <c>insufficient_funds</c>,
        /// <c>item_exceeds_dollar_limit</c>, <c>non_cash_item</c>, <c>not_authorized</c>,
        /// <c>post_dated</c>, <c>rcc_warranty_breach</c>, <c>refer_to_image</c>,
        /// <c>refer_to_maker</c>, <c>retired_or_ineligible_routing_number</c>,
        /// <c>signature_irregular</c>, <c>signature_missing</c>, <c>stale_dated</c>,
        /// <c>stop_payment</c>, <c>stripe_rejected</c>, <c>unable_to_locate_account</c>,
        /// <c>uncollected_funds</c>, <c>unusable_image</c>, or <c>warranty_breach</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("reason")]
        [STJS.JsonPropertyName("reason")]
        public string Reason { get; set; }

        /// <summary>
        /// Whether you can retry the FundingIntent.
        /// </summary>
        [JsonProperty("retryable")]
        [STJS.JsonPropertyName("retryable")]
        public bool Retryable { get; set; }
    }
}
