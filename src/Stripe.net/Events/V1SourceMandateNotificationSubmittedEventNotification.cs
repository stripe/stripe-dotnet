// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a mandate notification is successfully submitted.
    /// </summary>
    public class V1SourceMandateNotificationSubmittedEventNotification : V2.Core.EventNotification
    {
        public V1SourceMandateNotificationSubmittedEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceMandateNotificationSubmittedEvent>();
        }

        public Task<V1SourceMandateNotificationSubmittedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceMandateNotificationSubmittedEvent>();
        }
    }
}
