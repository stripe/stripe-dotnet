// File generated from our OpenAPI spec
namespace Stripe.Issuing
{
    using System;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CardShippingLatestTrackingEvent : StripeEntity<CardShippingLatestTrackingEvent>
    {
        /// <summary>
        /// What the carrier reported.
        /// One of: <c>arrived_at_facility</c>, <c>delivery_inferred</c>, <c>departed_facility</c>,
        /// <c>out_for_delivery</c>, <c>processing</c>, <c>received</c>, <c>rerouted</c>, or
        /// <c>returning_to_sender</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("event_type")]
        [STJS.JsonPropertyName("event_type")]
        public string EventType { get; set; }

        /// <summary>
        /// Where the carrier reports the event occurred, when known.
        /// </summary>
        [JsonProperty("location")]
        [STJS.JsonPropertyName("location")]
        public CardShippingLatestTrackingEventLocation Location { get; set; }

        /// <summary>
        /// Time at which the carrier reports the event occurred.
        /// </summary>
        [JsonProperty("occurred_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("occurred_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime OccurredAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
