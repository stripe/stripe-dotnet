// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs when a payment method maintenance window is rescheduled.
    /// </summary>
    public class V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEventNotification : V2.Core.EventNotification
    {
        public V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent FetchEvent()
        {
            return this.FetchEvent<V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent>();
        }

        public Task<V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V2CoreHealthPaymentMethodMaintenanceWindowRescheduledEvent>();
        }
    }
}
