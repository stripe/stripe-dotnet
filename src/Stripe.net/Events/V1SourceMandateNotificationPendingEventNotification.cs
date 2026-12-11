// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a source mandate notification is created in pending state.
    /// </summary>
    public class V1SourceMandateNotificationPendingEventNotification : V2.Core.EventNotification
    {
        public V1SourceMandateNotificationPendingEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceMandateNotificationPendingEvent>();
        }

        public Task<V1SourceMandateNotificationPendingEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceMandateNotificationPendingEvent>();
        }
    }
}
