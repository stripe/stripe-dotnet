// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a bank account attached to a customer enters an errored state after a
    /// failed payout.
    /// </summary>
    public class V1CustomerSourceErroredEventNotification : V2.Core.EventNotification
    {
        public V1CustomerSourceErroredEvent FetchEvent()
        {
            return this.FetchEvent<V1CustomerSourceErroredEvent>();
        }

        public Task<V1CustomerSourceErroredEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1CustomerSourceErroredEvent>();
        }
    }
}
