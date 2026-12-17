// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Stripe.Infrastructure;
    using STJS = System.Text.Json.Serialization;

    public class V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventData : StripeEntity<V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventData>
    {
        /// <summary>
        /// The insight ID.
        /// </summary>
        [JsonProperty("health_insight")]
        [STJS.JsonPropertyName("health_insight")]
        public string HealthInsight { get; set; }

        /// <summary>
        /// The maintenance window.
        /// </summary>
        [JsonProperty("maintenance_window")]
        [STJS.JsonPropertyName("maintenance_window")]
        public V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventDataMaintenanceWindow MaintenanceWindow { get; set; }

        /// <summary>
        /// A short description of the insight.
        /// </summary>
        [JsonProperty("summary")]
        [STJS.JsonPropertyName("summary")]
        public string Summary { get; set; }
    }
}
