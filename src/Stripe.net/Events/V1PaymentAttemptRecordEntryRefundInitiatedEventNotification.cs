// File generated from our OpenAPI spec
namespace Stripe.Events
{
    using System.Threading.Tasks;
    using Stripe.V2;

    /// <summary>
    /// Occurs whenever a refund for a payment attempt is initiated.
    /// </summary>
    public class V1PaymentAttemptRecordEntryRefundInitiatedEventNotification : V2.Core.EventNotification
    {
        public V1PaymentAttemptRecordEntryRefundInitiatedEvent FetchEvent()
        {
            return this.FetchEvent<V1PaymentAttemptRecordEntryRefundInitiatedEvent>();
        }

        public Task<V1PaymentAttemptRecordEntryRefundInitiatedEvent> FetchEventAsync()
        {
            return this.FetchEventAsync<V1PaymentAttemptRecordEntryRefundInitiatedEvent>();
        }
    }
}
