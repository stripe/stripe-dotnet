// File generated from our OpenAPI spec
namespace Stripe.V2.MoneyManagement
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class SpendingMandateStatusTransitions : StripeEntity<SpendingMandateStatusTransitions>
    {
        /// <summary>
        /// Timestamp describing when the SpendingMandate changed status to <c>canceled</c>.
        /// Represented as a RFC 3339 date &amp; time UTC value in millisecond precision.
        /// </summary>
        [JsonProperty("canceled_at")]
        [STJS.JsonPropertyName("canceled_at")]
        public DateTime? CanceledAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// Timestamp describing when the SpendingMandate was created. Represented as a RFC 3339
        /// date &amp; time UTC value in millisecond precision.
        /// </summary>
        [JsonProperty("created_at")]
        [STJS.JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
