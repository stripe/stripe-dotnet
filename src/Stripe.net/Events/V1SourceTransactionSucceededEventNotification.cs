// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a source transaction is confirmed.
    /// </summary>
    public class V1SourceTransactionSucceededEventNotification : V2.Core.EventNotification
    {
        public V1SourceTransactionSucceededEvent FetchEvent()
        {
            return this.FetchEvent<V1SourceTransactionSucceededEvent>();
        }

        public Task<V1SourceTransactionSucceededEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1SourceTransactionSucceededEvent>();
        }
    }
}
