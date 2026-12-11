// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a source transaction fails.
    /// </summary>
    public class V1SourceTransactionFailedEventNotification : V2.Core.EventNotification
    {
        public V1SourceTransactionFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceTransactionFailedEvent>();
        }

        public Task<V1SourceTransactionFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceTransactionFailedEvent>();
        }
    }
}
