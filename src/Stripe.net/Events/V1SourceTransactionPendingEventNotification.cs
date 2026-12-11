// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a source transaction is received in pending state.
    /// </summary>
    public class V1SourceTransactionPendingEventNotification : V2.Core.EventNotification
    {
        public V1SourceTransactionPendingEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceTransactionPendingEvent>();
        }

        public Task<V1SourceTransactionPendingEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceTransactionPendingEvent>();
        }
    }
}
