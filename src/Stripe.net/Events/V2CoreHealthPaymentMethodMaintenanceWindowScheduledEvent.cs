// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using STJS = System.Text.Json.Serialization;

    /// <summary>
    /// Occurs when a payment method maintenance window is scheduled.
    /// </summary>
    public class V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent : V2.Core.Event
    {
        /// <summary>
        /// Data for the v2.core.health.payment_method_maintenance_window.scheduled event.
        /// </summary>
        [JsonProperty("data")]
        [STJS.JsonPropertyName("data")]
        public V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventData Data { get; set; }
    }
}
