// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when a payment method maintenance window is rescheduled.
    /// </summary>
    public class V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent : V2.Core.Event
    {
        /// <summary>
        /// Data for the v2.core.health.payment_method_maintenance_window.rescheduled event.
        /// </summary>
        [JsonProperty("data")]
        [STJS.JsonPropertyName("data")]
        public V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventData Data { get; set; }
    }
}
