// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a refund against a payment attempt fails.
    /// </summary>
    public class V1PaymentAttemptRecordEntryRefundFailedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryRefundFailedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryRefundFailedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryRefundFailedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryRefundFailedEvent>();
        }
    }
}
