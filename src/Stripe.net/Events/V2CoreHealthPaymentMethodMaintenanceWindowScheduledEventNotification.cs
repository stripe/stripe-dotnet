// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs when a payment method maintenance window is scheduled.
    /// </summary>
    public class V2CoreHealthPaymentMethodMaintenanceWindowScheduledEventNotification : V2.Core.EventNotification
    {
        public V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent FetchEvent()
        {
            return this.FetchEvent<V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent>();
        }

        public Task<V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2CoreHealthPaymentMethodMaintenanceWindowScheduledEvent>();
        }
    }
}
