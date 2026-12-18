// File generated from our OpenAPI spec
namespace Stripe
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeOptionsConverter))]
    public class InvoiceSubscriptionDetailsBillingCycleAnchorOptions : INestedOptions
    {
        /// <summary>
        /// A Unix timestamp to use as the subscription's billing cycle anchor in the preview. For a
        /// new subscription, the timestamp must be in the future. For an existing subscription, the
        /// timestamp must be within one price interval of the current time. If the existing
        /// subscription has multiple items, Stripe considers the smallest interval among the
        /// recurring prices in the preview. Only valid when <c>type</c> is <c>timestamp</c>.
        /// </summary>
        [JsonProperty("timestamp")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("timestamp")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Determines how the subscription's billing cycle anchor behaves for the invoice preview.
        /// One of: <c>now</c>, <c>timestamp</c>, or <c>unchanged</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
