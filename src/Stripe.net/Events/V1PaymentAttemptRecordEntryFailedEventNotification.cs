// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt fails.
    /// </summary>
    public class V1PaymentAttemptRecordEntryFailedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryFailedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryFailedEvent>();
        }
    }
}
