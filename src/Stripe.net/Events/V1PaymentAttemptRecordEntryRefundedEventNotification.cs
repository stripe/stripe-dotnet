// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a payment attempt is refunded.
    /// </summary>
    public class V1PaymentAttemptRecordEntryRefundedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryRefundedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryRefundedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryRefundedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryRefundedEvent>();
        }
    }
}
