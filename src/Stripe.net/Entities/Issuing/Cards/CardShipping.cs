// File generated from our OpenAPI spec
namespace Stripe.Issuing
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    [STJS.JsonConverter(typeof(STJStripeEntityConverter))]
    public class CardShipping : StripeEntity<CardShipping>
    {
        [JsonProperty("address")]
        [STJS.JsonPropertyName("address")]
        public Address Address { get; set; }

        /// <summary>
        /// Address validation details for the shipment.
        /// </summary>
        [JsonProperty("address_validation")]
        [STJS.JsonPropertyName("address_validation")]
        public CardShippingAddressValidation AddressValidation { get; set; }

        /// <summary>
        /// The name of the business at the shipping address, used on the shipping label to ensure
        /// delivery when the card is shipped to a cardholder's workplace.
        /// </summary>
        [JsonProperty("business_name")]
        [STJS.JsonPropertyName("business_name")]
        public string BusinessName { get; set; }

        /// <summary>
        /// The delivery company that shipped a card.
        /// One of: <c>australia_post</c>, <c>correos</c>, <c>dhl</c>, <c>fedex</c>,
        /// <c>royal_mail</c>, or <c>usps</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("carrier")]
        [STJS.JsonPropertyName("carrier")]
        public string Carrier { get; set; }

        /// <summary>
        /// Additional information that may be required for clearing customs.
        /// </summary>
        [JsonProperty("customs")]
        [STJS.JsonPropertyName("customs")]
        public CardShippingCustoms Customs { get; set; }

        /// <summary>
        /// The time the card was reported as delivered. Null for undelivered or untracked
        /// shipments, or if Stripe has not recorded a delivery time.
        /// </summary>
        [JsonProperty("delivered_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("delivered_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? DeliveredAt { get; set; }

        /// <summary>
        /// A unix timestamp representing a best estimate of when the card will be delivered.
        /// </summary>
        [JsonProperty("eta")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("eta")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? Eta { get; set; }

        /// <summary>
        /// The most recent tracking event the carrier reported for the current shipment. Tracking
        /// events are observations reported by the carrier and do not change <c>status</c>.
        /// </summary>
        [JsonProperty("latest_tracking_event")]
        [STJS.JsonPropertyName("latest_tracking_event")]
        public CardShippingLatestTrackingEvent LatestTrackingEvent { get; set; }

        /// <summary>
        /// Recipient name.
        /// </summary>
        [JsonProperty("name")]
        [STJS.JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The phone number of the receiver of the shipment. Our courier partners will use this
        /// number to contact you in the event of card delivery issues. For individual shipments to
        /// the EU/UK, if this field is empty, we will provide them with the phone number provided
        /// when the cardholder was initially created.
        /// </summary>
        [JsonProperty("phone_number")]
        [STJS.JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Whether a signature is required for card delivery. This feature is only supported for US
        /// users. Standard shipping service does not support signature on delivery. Defaults to
        /// <c>false</c> for <c>standard</c>, <c>express</c>, and <c>priority</c> shipping; set it
        /// to <c>true</c> to require a signature for <c>express</c> or <c>priority</c> shipments.
        /// </summary>
        [JsonProperty("require_signature")]
        [STJS.JsonPropertyName("require_signature")]
        public bool? RequireSignature { get; set; }

        /// <summary>
        /// Shipment service, such as <c>standard</c> or <c>express</c>.
        /// One of: <c>express</c>, <c>priority</c>, or <c>standard</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("service")]
        [STJS.JsonPropertyName("service")]
        public string Service { get; set; }

        /// <summary>
        /// The time the card was reported as shipped. Null if Stripe has not recorded a shipment
        /// time.
        /// </summary>
        [JsonProperty("shipped_at")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        [STJS.JsonPropertyName("shipped_at")]
        [STJS.JsonConverter(typeof(STJUnixDateTimeConverter))]
        public DateTime? ShippedAt { get; set; }

        /// <summary>
        /// The delivery status of the card.
        /// One of: <c>canceled</c>, <c>delivered</c>, <c>failure</c>, <c>pending</c>,
        /// <c>returned</c>, <c>shipped</c>, or <c>submitted</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("status")]
        [STJS.JsonPropertyName("status")]
        public string Status { get; set; }

        /// <summary>
        /// Up to 50 of the most recent tracking events the carrier reported for the current
        /// shipment, newest first. Null when there are none. Only returned when expanded.
        /// </summary>
        [JsonProperty("tracking_events")]
        [STJS.JsonPropertyName("tracking_events")]
        public List<CardShippingTrackingEvent> TrackingEvents { get; set; }

        /// <summary>
        /// A tracking number for a card shipment.
        /// </summary>
        [JsonProperty("tracking_number")]
        [STJS.JsonPropertyName("tracking_number")]
        public string TrackingNumber { get; set; }

        /// <summary>
        /// A link to the shipping carrier's site where you can view detailed information about a
        /// card shipment.
        /// </summary>
        [JsonProperty("tracking_url")]
        [STJS.JsonPropertyName("tracking_url")]
        public string TrackingUrl { get; set; }

        /// <summary>
        /// Packaging options.
        /// One of: <c>bulk</c>, or <c>individual</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("type")]
        [STJS.JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
