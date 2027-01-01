// File generated from our OpenAPI spec
namespace Stripe.V2.Billing
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class ContractCancelOptions : BaseOptions
    {
        /// <summary>
        /// Optional cancellation comment.
        /// </summary>
        [JsonProperty("comment")]
        [STJS.JsonPropertyName("comment")]
        public string Comment { get; set; }

        /// <summary>
        /// When cancellation takes effect. Requests immediate cancellation if omitted.
        /// </summary>
        [JsonProperty("effective_at")]
        [STJS.JsonPropertyName("effective_at")]
        public ContractCancelEffectiveAtOptions EffectiveAt { get; set; }

        /// <summary>
        /// Optional cancellation feedback.
        /// One of: <c>customer_service</c>, <c>low_quality</c>, <c>missing_features</c>,
        /// <c>other</c>, <c>switched_service</c>, <c>too_complex</c>, <c>too_expensive</c>, or
        /// <c>unused</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("feedback")]
        [STJS.JsonPropertyName("feedback")]
        public string Feedback { get; set; }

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
        /// Whether Stripe prorates charges for partial service periods when the cancellation takes
        /// effect. With <c>prorated</c>, Stripe credits the unused part of a period that the
        /// customer already paid for. With <c>none</c>, Stripe doesn't create debits or credits.
        /// Defaults to <c>prorated</c>. To specify per-term proration behavior, use <c>terms</c>.
        /// One of: <c>none</c>, or <c>prorated</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("proration_behavior")]
        [STJS.JsonPropertyName("proration_behavior")]
        public string ProrationBehavior { get; set; }

        /// <summary>
        /// Proration settings for specific terms. Each entry overrides the top-level
        /// <c>proration_behavior</c> for one term. For example, set <c>proration_behavior:
        /// "none"</c> for a term to not give a credit for that term only.
        /// </summary>
        [JsonProperty("terms")]
        [STJS.JsonPropertyName("terms")]
        public List<ContractCancelTermOptions> Terms { get; set; }
    }
}
