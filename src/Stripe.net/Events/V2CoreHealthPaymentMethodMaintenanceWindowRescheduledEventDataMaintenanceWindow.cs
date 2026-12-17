// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventDataMaintenanceWindow : StripeEntity<V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventDataMaintenanceWindow>
    {
        /// <summary>
        /// The scheduled end time.
        /// </summary>
        [JsonProperty("ends_at")]
        [STJS.JsonPropertyName("ends_at")]
        public DateTime EndsAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;

        /// <summary>
        /// The payment method affected by maintenance.
        /// One of: <c>bancontact</c>, <c>blik</c>, <c>ideal</c>, <c>p24</c>, or <c>swish</c>.
        ///
        /// This enum can grow over time; additional values may be added in the future.
        /// </summary>
        [JsonProperty("payment_method_type")]
        [STJS.JsonPropertyName("payment_method_type")]
        public string PaymentMethodType { get; set; }

        /// <summary>
        /// The scheduled start time. Must be before ends_at.
        /// </summary>
        [JsonProperty("starts_at")]
        [STJS.JsonPropertyName("starts_at")]
        public DateTime StartsAt { get; set; } = Stripe.Infrastructure.DateTimeUtils.UnixEpoch;
    }
}
